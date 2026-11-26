using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using ShelteredSE.Core;

namespace ShelteredSE.Pages
{
    public sealed partial class InventoryPage : Page
    {
        private readonly List<InventoryRow> _all = new List<InventoryRow>();
        private readonly ObservableCollection<InventoryRow> _view = new ObservableCollection<InventoryRow>();

        public InventoryPage()
        {
            this.InitializeComponent();
            ItemList.ItemsSource = _view;
            Build();
        }

        private void Build()
        {
            if (!App.Session.IsLoaded)
            {
                CountText.Text = "未载入存档";
                ShowEmpty();
                return;
            }

            var inventory = App.Session.Root.SelectSingleNode("InventoryManager/inventory");
            if (inventory == null)
            {
                CountText.Text = "此存档没有物品节点";
                ShowEmpty();
                return;
            }

            foreach (XmlNode node in inventory.ChildNodes)
            {
                if (node.NodeType != XmlNodeType.Element) continue;

                var typeId = node.SelectSingleNode("type")?.InnerText
                             ?? (node.ChildNodes.Count > 0 ? node.ChildNodes[0].InnerText : "");
                var count = node.SelectSingleNode("count")?.InnerText
                             ?? (node.ChildNodes.Count > 1 ? node.ChildNodes[1].InnerText : "");

                var info = App.Session.Items.Find(node.Name, typeId);

                _all.Add(new InventoryRow
                {
                    SlotName = node.Name,
                    TypeId = typeId,
                    Name = info?.Name ?? ("未定义物品 (" + typeId + ")"),
                    Description = info?.Description ?? "未知",
                    Count = count,
                    XPath = "InventoryManager/inventory/" + node.Name + "/count"
                });
            }

            CountText.Text = _all.Count + " 个槽位";
            ApplyFilter("");
        }

        private void ShowEmpty()
        {
            EditorHost.Children.Clear();
            EditorHost.Children.Add(new TextBlock { Text = "选择左侧物品开始编辑", Opacity = 0.55 });
        }

        private void ApplyFilter(string query)
        {
            _view.Clear();
            foreach (var row in _all)
            {
                if (row.Matches(query)) _view.Add(row);
            }
            if (_view.Count > 0) ItemList.SelectedIndex = 0;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilter(SearchBox.Text);
        }

        private void ItemList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var row = ItemList.SelectedItem as InventoryRow;
            EditorHost.Children.Clear();

            if (row == null)
            {
                ShowEmpty();
                return;
            }

            EditorHost.Children.Add(new TextBlock
            {
                Text = "当前物品",
                FontSize = 11,
                FontWeight = FontWeights.Bold,
                CharacterSpacing = 80,
                Foreground = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["SwissRed"]
            });

            EditorHost.Children.Add(new TextBlock
            {
                Text = row.Name,
                FontSize = 32,
                FontWeight = FontWeights.Bold,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 8, 0, 0)
            });

            EditorHost.Children.Add(new TextBlock
            {
                Text = "编号 " + row.TypeId + "   槽位 " + row.SlotName,
                FontSize = 13,
                FontFamily = new Microsoft.UI.Xaml.Media.FontFamily("Consolas"),
                Opacity = 0.55,
                Margin = new Thickness(0, 4, 0, 0)
            });

            if (!string.IsNullOrEmpty(row.Description))
            {
                EditorHost.Children.Add(new TextBlock
                {
                    Text = row.Description,
                    FontSize = 15,
                    Opacity = 0.8,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 12, 0, 0)
                });
            }

            EditorHost.Children.Add(new Microsoft.UI.Xaml.Shapes.Rectangle
            {
                Height = 1,
                Fill = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["SwissBlack"],
                Margin = new Thickness(0, 24, 0, 0)
            });

            EditorHost.Children.Add(new TextBlock
            {
                Text = "数量",
                FontSize = 11,
                FontWeight = FontWeights.Bold,
                CharacterSpacing = 80,
                Margin = new Thickness(0, 24, 0, 8)
            });

            var number = new NumberBox
            {
                Minimum = 0,
                Maximum = 999999,
                FontSize = 15,
                SpinButtonPlacementMode = NumberBoxSpinButtonPlacementMode.Hidden,
                Width = 200,
                HorizontalAlignment = HorizontalAlignment.Left
            };
            if (double.TryParse(row.Count, out var v)) number.Value = v;
            number.ValueChanged += (s, args) =>
            {
                if (double.IsNaN(number.Value)) return;
                row.Count = ((long)number.Value).ToString();
                App.Session.SetValue(row.XPath, row.Count);
            };
            EditorHost.Children.Add(number);

            EditorHost.Children.Add(new TextBlock
            {
                Text = "数量会直接写回存档，保存后重新读档生效。",
                FontSize = 13,
                Opacity = 0.5,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 24, 0, 0)
            });
        }
    }
}
