using System.Collections.Generic;
using System.Xml;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using ShelteredSE.Controls;
using ShelteredSE.Core;

namespace ShelteredSE.Pages
{
    public sealed partial class SaveInfoPage : Page
    {
        private readonly List<FieldRow> _rows = new List<FieldRow>();

        public SaveInfoPage()
        {
            this.InitializeComponent();
            Build();
        }

        private void Build()
        {
            if (!App.Session.IsLoaded)
            {
                CountText.Text = "未载入存档";
                FieldEditor.Build(EditorHost, null);
                return;
            }

            var root = App.Session.Root;

            var saveInfo = root.SelectSingleNode("SaveInfo");
            if (saveInfo != null)
            {
                foreach (XmlNode node in saveInfo.ChildNodes)
                {
                    if (node.NodeType != XmlNodeType.Element) continue;
                    _rows.Add(Make("SaveInfo/" + node.Name, SaveLabels.ForSaveInfo(node.Name), node.InnerText, "存档字段 " + node.Name));
                }
            }

            AddWorld("神秘舱已启用", "FamilyManager/particleTintActive");
            AddWorld("神秘舱密码", "FamilyManager/particleTint");
            AddWorld("储水量", "WaterManager/storedWater");
            AddWorld("储水量上限", "WaterManager/maxStoredWater");
            AddWorld("食物储备", "FoodManager/rations");
            AddWorld("食物储备上限", "FoodManager/maxRations");
            AddWorld("生肉储备", "FoodManager/meat");
            AddWorld("生肉储备上限", "FoodManager/maxMeat");
            AddWorld("氧气水平", "EnvironmentManager/oxygenLevel");
            AddWorld("辐射水平", "EnvironmentManager/radiationLevel");
            AddWorld("游戏天数", "GameTime/days");
            AddWorld("游戏小时", "GameTime/hour");

            if (root.SelectSingleNode("Pet") != null)
            {
                AddWorld("宠物已死亡", "Pet/dead");
                AddWorld("宠物健康", "Pet/health");
                AddWorld("宠物饥饿度", "Pet/hunger");
            }

            FieldList.ItemsSource = _rows;
            CountText.Text = _rows.Count + " 个可编辑字段";
            FieldList.SelectedIndex = 0;
        }

        private void AddWorld(string label, string path)
        {
            var node = App.Session.Root.SelectSingleNode(path);
            var sub = node == null ? "此存档中没有该数据" : path;
            _rows.Add(Make(path, label, node?.InnerText ?? "", sub, node != null));
        }

        private FieldRow Make(string path, string label, string value, string sub, bool exists = true)
        {
            var row = new FieldRow
            {
                Label = label,
                SubLabel = sub,
                XPath = path,
                Kind = SaveSession.LooksBoolean(value) ? FieldKind.Boolean : FieldKind.Text,
                Value = value
            };
            return row;
        }

        private void FieldList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var row = FieldList.SelectedItem as FieldRow;
            FieldEditor.Build(EditorHost, row, () => Push(row));
            if (row != null) Push(row);
        }

        private void Push(FieldRow row)
        {
            if (row == null) return;
            App.Session.SetValue(row.XPath, row.Value);
        }
    }
}
