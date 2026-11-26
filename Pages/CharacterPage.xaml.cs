using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using ShelteredSE.Controls;
using ShelteredSE.Core;

namespace ShelteredSE.Pages
{
    public sealed partial class CharacterPage : Page
    {
        public CharacterPage()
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

            var members = App.Session.Root.SelectSingleNode("FamilyMembers");
            if (members == null)
            {
                CountText.Text = "此存档没有家庭成员节点";
                FieldEditor.Build(EditorHost, null);
                return;
            }

            int count = 0;
            foreach (XmlNode member in members.ChildNodes)
            {
                if (member.NodeType != XmlNodeType.Element) continue;

                var name = (member.SelectSingleNode("firstName")?.InnerText ?? "")
                         + " " + (member.SelectSingleNode("lastName")?.InnerText ?? "");
                var memberNode = new TreeViewNode { Content = name.Trim(), IsExpanded = count == 0 };
                var basePath = "FamilyMembers/" + member.Name;

                memberNode.Children.Add(BuildGroup(member, "常规", basePath, new[]
                {
                    ("名", "/firstName"), ("姓", "/lastName"), ("健康", "/health"), ("健康上限", "/maxHealth"),
                    ("行走速度", "/walkSpeed"), ("攀爬速度", "/ladderSpeed"),
                    ("饥饿", "/BehaviourStats/hunger/value"), ("口渴", "/BehaviourStats/thirst/value"),
                    ("疲劳", "/BehaviourStats/fatigue/value"), ("脏污", "/BehaviourStats/dirtiness/value"),
                    ("如厕", "/BehaviourStats/toilet/value"), ("压力", "/BehaviourStats/stress/value"),
                    ("创伤", "/BehaviourStats/trauma/value"), ("忠诚", "/BehaviourStats/loyalty/value")
                }, false));

                memberNode.Children.Add(BuildGroup(member, "外观", basePath, new[]
                {
                    ("头部贴图", "/headTexture"), ("躯干贴图", "/torsoTexture"), ("腿部贴图", "/legTexture"),
                    ("发色", "/hairColor"), ("肤色", "/skinColor"), ("上衣颜色", "/shirtColor"), ("裤子颜色", "/pantsColor")
                }, true));

                var traitNode = new TreeViewNode { Content = "特质", IsExpanded = false };
                traitNode.Children.Add(new TreeViewNode
                {
                    Content = new FieldRow
                    {
                        Label = "成员特质",
                        SubLabel = "该功能暂未开放，本版本不提供修改",
                        XPath = basePath + "/Traits",
                        Kind = FieldKind.Text,
                        Value = "",
                        IsReadOnly = true
                    }
                });
                memberNode.Children.Add(traitNode);

                memberNode.Children.Add(BuildGroup(member, "属性", basePath, new[]
                {
                    ("力量", "/BaseStats/Strength/level"), ("灵巧", "/BaseStats/Dexterity/level"),
                    ("智力", "/BaseStats/Intelligence/level"), ("魅力", "/BaseStats/Charisma/level"),
                    ("感知", "/BaseStats/Perception/level")
                }, false));

                memberNode.Children.Add(BuildGroup(member, "疾病", basePath, new[]
                {
                    ("辐射病", "/Illnesses/RadiationPoisoning/active"), ("营养不良", "/Illnesses/Malnourishment/active"),
                    ("感染", "/Illnesses/Infection/active"), ("食物中毒", "/Illnesses/FoodPoisoning/active"),
                    ("出血", "/Illnesses/Bleeding/active"), ("窒息", "/Illnesses/Suffocating/active"),
                    ("心脏衰弱", "/Illnesses/WeakHeart/active")
                }, false));

                CharTree.RootNodes.Add(memberNode);
                count++;
            }

            CountText.Text = count + " 名家庭成员";

            // 默认展开第一位成员并选中第一个字段，避免右侧空白
            if (CharTree.RootNodes.Count > 0)
            {
                var first = CharTree.RootNodes[0];
                first.IsExpanded = true;
                if (first.Children.Count > 0)
                {
                    var group = first.Children[0];
                    group.IsExpanded = true;
                    if (group.Children.Count > 0)
                    {
                        CharTree.SelectedNode = group.Children[0];
                    }
                }
            }
        }

        private TreeViewNode BuildGroup(XmlNode member, string title, string basePath,
            (string Label, string Suffix)[] fields, bool colorGroup)
        {
            var group = new TreeViewNode { Content = title, IsExpanded = false };

            foreach (var (label, suffix) in fields)
            {
                var path = basePath + suffix;
                var node = member.SelectSingleNode(suffix.TrimStart('/'));

                if (colorGroup)
                {
                    if (node?.Attributes == null) continue;
                    for (int i = 0; i < node.Attributes.Count; i++)
                    {
                        var attrName = node.Attributes[i].Name;
                        var raw = node.Attributes[i].InnerText;
                        double.TryParse(raw, out var d);
                        group.Children.Add(new TreeViewNode
                        {
                            Content = new FieldRow
                            {
                                Label = label + " · " + attrName,
                                SubLabel = path + "  (" + attrName + ")",
                                XPath = path + "|" + i,
                                Kind = FieldKind.ColorComponent,
                                Value = ((int)Math.Floor(d * 255)).ToString(),
                                AttributeName = attrName
                            }
                        });
                    }
                    continue;
                }

                var text = node?.InnerText ?? "";
                var row = new FieldRow
                {
                    Label = label,
                    SubLabel = path,
                    XPath = path,
                    Kind = SaveSession.LooksBoolean(text) ? FieldKind.Boolean : FieldKind.Text,
                    Value = text
                };

                if (suffix == "/Traits")
                {
                    row.Kind = FieldKind.Text;
                }

                group.Children.Add(new TreeViewNode { Content = row });
            }

            return group;
        }

        private void CharTree_SelectionChanged(TreeView sender, TreeViewSelectionChangedEventArgs args)
        {
            var row = sender.SelectedNode?.Content as FieldRow;
            FieldEditor.Build(EditorHost, row, () => Push(row));
        }

        private void Push(FieldRow row)
        {
            if (row == null || string.IsNullOrEmpty(row.XPath)) return;

            var parts = row.XPath.Split('|');
            if (parts.Length == 2 && int.TryParse(parts[1], out var attrIndex))
            {
                var value = double.TryParse(row.Value, out var v) ? v / 255.0 : 0;
                App.Session.SetAttribute(parts[0], attrIndex, value.ToString("0.################"));
            }
            else
            {
                App.Session.SetValue(row.XPath, row.Value);
            }
        }
    }
}
