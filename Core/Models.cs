using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ShelteredSE.Core
{
    public abstract class Bindable : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void Raise([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        protected bool Set<T>(ref T field, T value, [CallerMemberName] string name = null)
        {
            if (Equals(field, value)) return false;
            field = value;
            Raise(name);
            return true;
        }
    }

    /// <summary>通用字段行：存档信息页、角色编辑器、存档树共用。</summary>
    public sealed class FieldRow : Bindable
    {
        private string _value;

        public string Label { get; set; } = "";
        public string SubLabel { get; set; } = "";
        public string XPath { get; set; } = "";

        /// <summary>普通文本字段 / 布尔字段 / 颜色分量（0-255，写回时除以 255）。</summary>
        public FieldKind Kind { get; set; } = FieldKind.Text;

        /// <summary>颜色分量在 XML 中的属性名，如 r / g / b / a。</summary>
        public string AttributeName { get; set; }

        /// <summary>存档树页直接持有 XML 节点，避免再拼一遍路径。</summary>
        public System.Xml.XmlNode Xml { get; set; }

        /// <summary>只读字段：只显示说明，不生成输入控件，避免误写。</summary>
        public bool IsReadOnly { get; set; }

        public string Value
        {
            get => _value;
            set
            {
                if (Set(ref _value, value))
                {
                    Raise(nameof(BoolValue));
                }
            }
        }

        /// <summary>给 ToggleSwitch / ComboBox 用的布尔视图。</summary>
        public bool BoolValue
        {
            get => string.Equals(_value, "True", System.StringComparison.OrdinalIgnoreCase);
            set => Value = value ? "True" : "False";
        }

        public override string ToString() => Label;
    }

    public enum FieldKind
    {
        Text,
        Boolean,
        ColorComponent,
        /// <summary>普通整数（如设施完好度 0-100），不做换算。</summary>
        Integer
    }

    /// <summary>庇护所设施一行。</summary>
    public sealed class FacilityRow : Bindable
    {
        private bool _isEnabled;

        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public string ObjType { get; set; } = "";
        public string Position { get; set; } = "";
        public string LevelText { get; set; } = "-";
        public System.Xml.XmlNode Node { get; set; }

        public bool IsEnabled
        {
            get => _isEnabled;
            set
            {
                if (Set(ref _isEnabled, value)) Raise(nameof(StatusText));
            }
        }

        public string StatusText => IsEnabled ? "启用" : "停用";

        public bool Matches(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return true;
            query = query.Trim();
            return Name.IndexOf(query, System.StringComparison.OrdinalIgnoreCase) >= 0
                || ObjType.IndexOf(query, System.StringComparison.OrdinalIgnoreCase) >= 0
                || Category.IndexOf(query, System.StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }

    /// <summary>物品栏一行。</summary>
    public sealed class InventoryRow : Bindable
    {
        private string _count;

        public string Name { get; set; } = "";
        public string TypeId { get; set; } = "";
        public string Description { get; set; } = "";
        public string SlotName { get; set; } = "";
        public string XPath { get; set; } = "";

        public string Count
        {
            get => _count;
            set => Set(ref _count, value);
        }

        /// <summary>搜索匹配：名称 / 类型 ID / 说明。</summary>
        public bool Matches(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return true;
            query = query.Trim();
            return Name.IndexOf(query, System.StringComparison.OrdinalIgnoreCase) >= 0
                || TypeId.IndexOf(query, System.StringComparison.OrdinalIgnoreCase) >= 0
                || Description.IndexOf(query, System.StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
