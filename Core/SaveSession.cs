using System;
using System.IO;
using System.Text;
using System.Xml;

namespace ShelteredSE.Core
{
    /// <summary>
    /// 一份已解密的存档。写回时沿用原程序的流程：先 XmlDocument.Save 到临时文件，
    /// 再整体异或，保证输出字节与旧版工具一致。
    /// </summary>
    public sealed class SaveSession
    {
        public string FilePath { get; private set; }
        public XmlDocument Doc { get; private set; }
        public ItemDatabase Items { get; } = new ItemDatabase();

        public bool IsLoaded => Doc != null && Doc.DocumentElement != null;

        public event Action Loaded;

        public void EnsureItemDatabase(string csvPath)
        {
            if (Items.ByIndex.Count == 0)
            {
                Items.Load(csvPath);
            }
        }

        public void Load(string path)
        {
            var raw = File.ReadAllBytes(path);
            var plain = SaveCipher.Transform(raw);
            var text = Encoding.UTF8.GetString(plain);

            var doc = new XmlDocument();
            try
            {
                doc.LoadXml(text);
            }
            catch (XmlException)
            {
                throw new InvalidDataException("这不是有效的 Sheltered 存档文件。");
            }

            if (doc.DocumentElement == null || doc.DocumentElement.Name != "root")
            {
                throw new InvalidDataException("这不是有效的 Sheltered 存档文件。");
            }

            Doc = doc;
            FilePath = path;
            Loaded?.Invoke();
        }

        public void Save(string path)
        {
            if (!IsLoaded) throw new InvalidOperationException("尚未载入存档。");

            var temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                Doc.Save(temp);
                var bytes = File.ReadAllBytes(temp);
                File.WriteAllBytes(path, SaveCipher.Transform(bytes));
            }
            finally
            {
                if (File.Exists(temp)) File.Delete(temp);
            }
        }

        public XmlNode Select(string xpath) => Root?.SelectSingleNode(xpath);

        /// <summary>存档根元素 &lt;root&gt;，所有路径都相对它。</summary>
        public XmlElement Root => Doc?.DocumentElement;

        public string GetValue(string xpath)
        {
            var node = Select(xpath);
            return node?.InnerText ?? "";
        }

        public void SetValue(string xpath, string value)
        {
            var node = Select(xpath);
            if (node != null) node.InnerText = value ?? "";
        }

        public string GetAttribute(string xpath, int attributeIndex)
        {
            var node = Select(xpath);
            if (node?.Attributes == null || attributeIndex >= node.Attributes.Count) return "";
            return node.Attributes[attributeIndex].InnerText;
        }

        public void SetAttribute(string xpath, int attributeIndex, string value)
        {
            var node = Select(xpath);
            if (node?.Attributes == null || attributeIndex >= node.Attributes.Count) return;
            node.Attributes[attributeIndex].InnerText = value ?? "";
        }

        public static bool LooksBoolean(string value)
        {
            return value.Equals("True", StringComparison.OrdinalIgnoreCase)
                || value.Equals("False", StringComparison.OrdinalIgnoreCase);
        }
    }
}
