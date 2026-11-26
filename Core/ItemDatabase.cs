using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ShelteredSE.Core
{
    public sealed class ItemInfo
    {
        public string TypeId { get; set; } = "";
        public int Index { get; set; } = -1;
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
    }

    /// <summary>
    /// 读取 Sheltered - Item #.csv，按槽位号与类型 ID 建立索引。
    /// 列格式：type,i#,Item,Notes,Further notes,Edit notes,,Notes
    /// </summary>
    public sealed class ItemDatabase
    {
        public readonly Dictionary<int, ItemInfo> ByIndex = new Dictionary<int, ItemInfo>();
        public readonly Dictionary<string, ItemInfo> ByType = new Dictionary<string, ItemInfo>();

        public void Load(string csvPath)
        {
            ByIndex.Clear();
            ByType.Clear();
            if (!File.Exists(csvPath)) return;

            foreach (var line in File.ReadAllLines(csvPath, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(',');
                if (parts.Length < 3) continue;

                var typeId = parts[0].Trim();
                var indexText = parts[1].Trim();
                if (typeId == "type" || indexText == "i#") continue;

                var notes = new List<string>();
                for (int i = 3; i < parts.Length; i++)
                {
                    var note = parts[i].Trim();
                    if (!string.IsNullOrEmpty(note)) notes.Add(note);
                }

                var info = new ItemInfo
                {
                    TypeId = typeId,
                    Name = parts[2].Trim(),
                    Description = string.Join(" | ", notes)
                };

                if (int.TryParse(indexText, out var idx))
                {
                    info.Index = idx;
                    ByIndex[idx] = info;
                }
                if (!string.IsNullOrEmpty(typeId))
                {
                    ByType[typeId] = info;
                }
            }
        }

        public ItemInfo Find(string slotName, string typeId)
        {
            if (slotName.StartsWith("i") && int.TryParse(slotName.Substring(1), out var slot)
                && ByIndex.TryGetValue(slot, out var bySlot))
            {
                return bySlot;
            }
            if (!string.IsNullOrEmpty(typeId) && ByType.TryGetValue(typeId, out var byType))
            {
                return byType;
            }
            return null;
        }
    }
}
