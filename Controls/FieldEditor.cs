using System;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using ShelteredSE.Core;

namespace ShelteredSE.Controls
{
    /// <summary>根据字段类型动态生成右侧编辑区（瑞士风格：大标题 + 直角输入框）。</summary>
    public static class FieldEditor
    {
        private static Style Res(string key) => (Style)Application.Current.Resources[key];
        private static Brush ResBrush(string key) => (Brush)Application.Current.Resources[key];

        public static void Build(Panel host, FieldRow row, Action onChanged = null)
        {
            host.Children.Clear();

            if (row == null)
            {
                host.Children.Add(new TextBlock
                {
                    Text = "选择左侧条目开始编辑",
                    FontSize = 13,
                    Opacity = 0.45,
                    FontFamily = (FontFamily)Application.Current.Resources["SwissFont"]
                });
                return;
            }

            host.Children.Add(new TextBlock
            {
                Text = "当前字段",
                Style = Res("SwissLabel"),
                Foreground = ResBrush("SwissRed")
            });

            host.Children.Add(new TextBlock
            {
                Text = row.Label,
                Style = Res("SwissHeading"),
                Margin = new Thickness(0, 8, 0, 0)
            });

            if (!string.IsNullOrEmpty(row.SubLabel))
            {
                host.Children.Add(new TextBlock
                {
                    Text = row.SubLabel,
                    FontSize = 13,
                    FontFamily = new FontFamily("Consolas"),
                    Opacity = 0.55,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 4, 0, 0)
                });
            }

            host.Children.Add(new Rectangle
            {
                Height = 1,
                Fill = ResBrush("SwissBlack"),
                Margin = new Thickness(0, 24, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Stretch
            });

            if (row.IsReadOnly)
            {
                host.Children.Add(new TextBlock
                {
                    Text = "该字段为只读，避免误改导致存档异常",
                    FontSize = 13,
                    Opacity = 0.55,
                    Margin = new Thickness(0, 16, 0, 0),
                    TextWrapping = TextWrapping.Wrap
                });
                return;
            }

            host.Children.Add(new TextBlock
            {
                Text = "值",
                Style = Res("SwissLabel"),
                Foreground = ResBrush("SwissBlack"),
                Margin = new Thickness(0, 24, 0, 8)
            });

            host.Children.Add(BuildInput(row, onChanged));
        }

        /// <summary>一次渲染多个字段（存档树选中节点时用）。</summary>
        public static void BuildList(Panel host, System.Collections.Generic.IList<FieldRow> rows, Action<FieldRow> onChanged)
        {
            host.Children.Clear();

            if (rows == null || rows.Count == 0)
            {
                host.Children.Add(new TextBlock { Text = "该节点没有可编辑内容", Opacity = 0.45, FontSize = 13 });
                return;
            }

            foreach (var row in rows)
            {
                host.Children.Add(new TextBlock
                {
                    Text = row.Label,
                    Style = Res("SwissLabel"),
                    Foreground = ResBrush("SwissRed"),
                    Margin = new Thickness(0, 20, 0, 6)
                });

                if (row.IsReadOnly)
                {
                    host.Children.Add(new TextBlock { Text = "（只读）", FontSize = 13, Opacity = 0.5 });
                    continue;
                }

                host.Children.Add(BuildInput(row, () => onChanged(row)));
            }
        }

        public static FrameworkElement BuildInput(FieldRow row, Action onChanged)
        {
            switch (row.Kind)
            {
                case FieldKind.Boolean:
                {
                    // 瑞士风格里没有开关这种圆角控件，用方形勾选框
                    var check = new CheckBox
                    {
                        Content = "开启",
                        IsChecked = row.BoolValue,
                        FontSize = 15,
                        MinWidth = 0,
                        Margin = new Thickness(0, 4, 0, 0)
                    };
                    check.Checked += (s, e) =>
                    {
                        row.BoolValue = true;
                        onChanged?.Invoke();
                    };
                    check.Unchecked += (s, e) =>
                    {
                        row.BoolValue = false;
                        onChanged?.Invoke();
                    };
                    return check;
                }

                case FieldKind.Integer:
                {
                    var number = new NumberBox
                    {
                        Minimum = 0,
                        Maximum = 999999,
                        FontSize = 15,
                        Width = 180,
                        HorizontalAlignment = HorizontalAlignment.Left
                    };
                    if (double.TryParse(row.Value, out var iv)) number.Value = iv;
                    number.ValueChanged += (s, e) =>
                    {
                        if (double.IsNaN(number.Value)) return;
                        row.Value = ((long)number.Value).ToString();
                        onChanged?.Invoke();
                    };
                    return number;
                }

                case FieldKind.ColorComponent:
                {
                    var number = new NumberBox
                    {
                        Minimum = 0,
                        Maximum = 255,
                        FontSize = 15,
                        Width = 180,
                        HorizontalAlignment = HorizontalAlignment.Left
                    };
                    if (double.TryParse(row.Value, out var v)) number.Value = v;
                    number.ValueChanged += (s, e) =>
                    {
                        if (double.IsNaN(number.Value)) return;
                        row.Value = ((int)number.Value).ToString();
                        onChanged?.Invoke();
                    };
                    return number;
                }

                default:
                {
                    var box = new TextBox
                    {
                        Text = row.Value ?? "",
                        FontSize = 15,
                        Width = 440,
                        Padding = new Thickness(12, 8, 12, 8),
                        HorizontalAlignment = HorizontalAlignment.Left
                    };
                    box.TextChanged += (s, e) =>
                    {
                        row.Value = box.Text;
                        onChanged?.Invoke();
                    };
                    return box;
                }
            }
        }
    }
}
