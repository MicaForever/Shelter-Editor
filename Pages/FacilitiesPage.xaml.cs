using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;
using ShelteredSE.Controls;
using ShelteredSE.Core;

namespace ShelteredSE.Pages
{
    public sealed partial class FacilitiesPage : Page
    {
        private readonly List<FacilityRow> _all = new List<FacilityRow>();
        private readonly ObservableCollection<FacilityRow> _view = new ObservableCollection<FacilityRow>();

        public FacilitiesPage()
        {
            this.InitializeComponent();
            FacilityList.ItemsSource = _view;
            Build();
        }

        private void Build()
        {
            if (!App.Session.IsLoaded)
            {
                CountText.Text = "未载入存档";
                ShowPlaceholder("打开存档后可查看庇护所设施");
                return;
            }

            Collect("initial_objects", "初始设施");
            Collect("spawned_objects", "已建造");

            CountText.Text = _all.Count + " 个设施";
            ApplyFilter("");
        }

        private void Collect(string parentName, string category)
        {
            var parent = App.Session.Root.SelectSingleNode(parentName);
            if (parent == null) return;

            foreach (XmlNode node in parent.ChildNodes)
            {
                if (node.NodeType != XmlNodeType.Element) continue;

                var pos = node.SelectSingleNode("transform/pos");
                var x = pos?.Attributes?["x"]?.InnerText ?? "";
                var y = pos?.Attributes?["y"]?.InnerText ?? "";

                _all.Add(new FacilityRow
                {
                    Name = node.SelectSingleNode("name")?.InnerText ?? node.Name,
                    Category = category,
                    ObjType = node.SelectSingleNode("objType")?.InnerText ?? "",
                    LevelText = FirstLevel(node) ?? "-",
                    Position = string.IsNullOrEmpty(x) ? "" : "X " + x + "   Y " + y,
                    IsEnabled = node.SelectSingleNode("enabled")?.InnerText == "True",
                    Node = node
                });
            }
        }

        /// <summary>等级位于 UpgradeObject/upgrade_levels/iN/level。</summary>
        private static string FirstLevel(XmlNode node)
        {
            var direct = node.SelectSingleNode("level");
            if (direct != null) return direct.InnerText;

            var levels = node.SelectSingleNode("UpgradeObject/upgrade_levels");
            if (levels != null)
            {
                foreach (XmlNode slot in levels.ChildNodes)
                {
                    if (slot.NodeType != XmlNodeType.Element) continue;
                    var level = slot.SelectSingleNode("level");
                    if (level != null) return level.InnerText;
                }
            }
            return null;
        }

        private void ShowPlaceholder(string text)
        {
            EditorHost.Children.Clear();
            EditorHost.Children.Add(new TextBlock { Text = text, Opacity = 0.5, FontSize = 13 });
        }

        private void ApplyFilter(string query)
        {
            _view.Clear();
            foreach (var row in _all)
            {
                if (row.Matches(query)) _view.Add(row);
            }
            if (_view.Count > 0) FacilityList.SelectedIndex = 0;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilter(SearchBox.Text);
        }

        private void FacilityList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var row = FacilityList.SelectedItem as FacilityRow;
            EditorHost.Children.Clear();

            if (row == null)
            {
                ShowPlaceholder("选择左侧设施开始编辑");
                return;
            }

            EditorHost.Children.Add(new TextBlock
            {
                Text = "设施",
                Style = (Style)Application.Current.Resources["SwissLabel"],
                Foreground = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["SwissRed"]
            });

            EditorHost.Children.Add(new TextBlock
            {
                Text = row.Name,
                FontSize = 32,
                FontWeight = FontWeights.Bold,
                FontFamily = (Microsoft.UI.Xaml.Media.FontFamily)Application.Current.Resources["SwissFontBold"],
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 8, 0, 0)
            });

            var meta = row.Category + "  ·  类型 " + row.ObjType;
            if (!string.IsNullOrEmpty(row.Position)) meta += "\n" + row.Position;

            EditorHost.Children.Add(new TextBlock
            {
                Text = meta,
                FontSize = 13,
                FontFamily = new Microsoft.UI.Xaml.Media.FontFamily("Consolas"),
                Opacity = 0.55,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 4, 0, 0)
            });

            EditorHost.Children.Add(new Rectangle
            {
                Height = 1,
                Fill = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["SwissBlack"],
                Margin = new Thickness(0, 24, 0, 0)
            });

            var fields = new List<FieldRow>();

            var levelsRoot = row.Node.SelectSingleNode("UpgradeObject/upgrade_levels");
            if (levelsRoot != null)
            {
                int count = 0;
                foreach (XmlNode slot in levelsRoot.ChildNodes)
                {
                    if (slot.NodeType == XmlNodeType.Element) count++;
                }

                foreach (XmlNode slot in levelsRoot.ChildNodes)
                {
                    if (slot.NodeType != XmlNodeType.Element) continue;
                    var levelNode = slot.SelectSingleNode("level");
                    if (levelNode == null) continue;

                    var label = count > 1
                        ? "等级 · 路径 " + (slot.SelectSingleNode("path")?.InnerText ?? slot.Name)
                        : "等级";

                    fields.Add(new FieldRow
                    {
                        Label = label,
                        Kind = FieldKind.Integer,
                        Value = levelNode.InnerText,
                        Xml = levelNode
                    });
                }
            }
            else
            {
                var directLevel = row.Node.SelectSingleNode("level");
                if (directLevel != null)
                {
                    fields.Add(new FieldRow
                    {
                        Label = "等级",
                        Kind = FieldKind.Integer,
                        Value = directLevel.InnerText,
                        Xml = directLevel
                    });
                }
            }

            var enabledNode = row.Node.SelectSingleNode("enabled");
            if (enabledNode != null)
            {
                fields.Add(new FieldRow
                {
                    Label = "启用",
                    Kind = FieldKind.Boolean,
                    Value = enabledNode.InnerText,
                    Xml = enabledNode
                });
            }

            var visibleNode = row.Node.SelectSingleNode("visible");
            if (visibleNode != null)
            {
                fields.Add(new FieldRow
                {
                    Label = "可见",
                    Kind = FieldKind.Boolean,
                    Value = visibleNode.InnerText,
                    Xml = visibleNode
                });
            }

            var healthNode = row.Node.SelectSingleNode("health");
            if (healthNode != null)
            {
                fields.Add(new FieldRow
                {
                    Label = "完好度",
                    Kind = FieldKind.Integer,
                    Value = healthNode.InnerText,
                    Xml = healthNode
                });
            }

            if (fields.Count == 0)
            {
                ShowPlaceholder("该设施没有可编辑的通用字段，可在「存档树」中查看完整结构");
                return;
            }

            var host = new StackPanel { Spacing = 4 };
            HostPadding(host);
            EditorHost.Children.Add(host);

            FieldEditor.BuildList(host, fields, field =>
            {
                field.Xml.InnerText = field.Value ?? "";

                if (field.Label == "启用")
                {
                    row.IsEnabled = field.BoolValue;
                }
                else if (field.Label.StartsWith("等级"))
                {
                    row.LevelText = field.Value;
                }
            });
        }

        private static void HostPadding(Panel host)
        {
            host.Margin = new Thickness(0, 8, 0, 0);
        }
    }
}
