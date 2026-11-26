using System.Collections.Generic;
using System.Xml;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using ShelteredSE.Controls;
using ShelteredSE.Core;

namespace ShelteredSE.Pages
{
    /// <summary>树节点的显示包装：Text 给界面看，Xml 用于定位真实节点。</summary>
    public sealed class XmlTreeItem
    {
        public XmlNode Xml { get; set; }
        public string Text { get; set; }
        public override string ToString() => Text;
    }

    public sealed partial class TreePage : Page
    {
        private sealed class Placeholder
        {
            public static readonly Placeholder Instance = new Placeholder();
            public override string ToString() => "…";
        }

        public TreePage()
        {
            this.InitializeComponent();
            Build();
        }

        private void Build()
        {
            if (!App.Session.IsLoaded)
            {
                EditorHost.Children.Clear();
                EditorHost.Children.Add(new TextBlock { Text = "未载入存档", Opacity = 0.55 });
                return;
            }

            var root = App.Session.Root;
            foreach (XmlNode child in root.ChildNodes)
            {
                if (child.NodeType != XmlNodeType.Element) continue;
                XmlTree.RootNodes.Add(CreateNode(child, true));
            }

            EditorHost.Children.Clear();
            EditorHost.Children.Add(new TextBlock
            {
                Text = "展开左侧节点并选中，可编辑该节点的属性和文本",
                Opacity = 0.55
            });

            // 默认展开第一个顶层节点，避免进来是空白树
            if (XmlTree.RootNodes.Count > 0)
            {
                var first = XmlTree.RootNodes[0];
                EnsureExpanded(first);
                first.IsExpanded = true;
            }
        }

        private TreeViewNode CreateNode(XmlNode xml, bool topLevel)
        {
            var node = new TreeViewNode
            {
                Content = new XmlTreeItem
                {
                    Xml = xml,
                    Text = SaveLabels.ForTreeNode(xml.Name, topLevel)
                }
            };

            if (HasElementChildren(xml))
            {
                node.Children.Add(new TreeViewNode { Content = Placeholder.Instance });
            }

            return node;
        }

        private static bool HasElementChildren(XmlNode xml)
        {
            foreach (XmlNode child in xml.ChildNodes)
            {
                if (child.NodeType == XmlNodeType.Element) return true;
            }
            return false;
        }

        private void XmlTree_Expanding(TreeView sender, TreeViewExpandingEventArgs args)
        {
            EnsureExpanded(args.Node);
        }

        private void EnsureExpanded(TreeViewNode node)
        {
            if (node.Children.Count != 1 || !(node.Children[0].Content is Placeholder)) return;

            node.Children.Clear();
            if (node.Content is XmlTreeItem item)
            {
                foreach (XmlNode child in item.Xml.ChildNodes)
                {
                    if (child.NodeType != XmlNodeType.Element) continue;
                    node.Children.Add(CreateNode(child, false));
                }
            }
        }

        private void XmlTree_SelectionChanged(TreeView sender, TreeViewSelectionChangedEventArgs args)
        {
            var item = sender.SelectedNode?.Content as XmlTreeItem;
            if (item == null)
            {
                EditorHost.Children.Clear();
                return;
            }

            var rows = new List<FieldRow>();

            if (item.Xml.Attributes != null)
            {
                foreach (XmlAttribute attr in item.Xml.Attributes)
                {
                    rows.Add(new FieldRow
                    {
                        Label = "@" + attr.Name,
                        Kind = FieldKind.Text,
                        Value = attr.InnerText,
                        Xml = attr
                    });
                }
            }

            if (!HasElementChildren(item.Xml) && !string.IsNullOrEmpty(item.Xml.InnerText))
            {
                rows.Add(new FieldRow
                {
                    Label = "#text",
                    Kind = FieldKind.Text,
                    Value = item.Xml.InnerText,
                    Xml = item.Xml
                });
            }

            if (rows.Count == 0)
            {
                EditorHost.Children.Clear();
                EditorHost.Children.Add(new TextBlock
                {
                    Text = "该节点没有可编辑的属性或文本（展开查看子节点）",
                    Opacity = 0.55
                });
                return;
            }

            EditorHost.Children.Clear();
            EditorHost.Children.Add(new TextBlock
            {
                Text = "节点",
                FontSize = 11,
                FontWeight = Microsoft.UI.Text.FontWeights.Bold,
                CharacterSpacing = 80,
                Foreground = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["SwissRed"]
            });
            EditorHost.Children.Add(new TextBlock
            {
                Text = SaveLabels.ForTreeNode(item.Xml.Name, false),
                FontSize = 32,
                FontWeight = Microsoft.UI.Text.FontWeights.Bold,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 8, 0, 0)
            });
            EditorHost.Children.Add(new TextBlock
            {
                Text = item.Xml.Name + "  ·  " + rows.Count + " 个可编辑字段",
                FontSize = 13,
                FontFamily = new Microsoft.UI.Xaml.Media.FontFamily("Consolas"),
                Opacity = 0.55,
                Margin = new Thickness(0, 4, 0, 8)
            });

            var host = new StackPanel { Spacing = 4 };
            EditorHost.Children.Add(host);
            FieldEditor.BuildList(host, rows, row => Push(row));
        }

        private void Push(FieldRow row)
        {
            if (row?.Xml == null) return;
            row.Xml.InnerText = row.Value ?? "";
        }
    }
}
