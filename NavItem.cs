using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace ShelteredSE
{
    /// <summary>左侧导航项：编号 + 标题 + 激活态（左侧竖线变红）。</summary>
    public sealed class NavItem : Core.Bindable
    {
        private bool _isActive;

        public string Index { get; set; }
        public string Title { get; set; }
        public string Tag { get; set; }

        public bool IsActive
        {
            get => _isActive;
            set
            {
                if (Set(ref _isActive, value))
                {
                    Raise(nameof(RuleBrush));
                }
            }
        }

        public SolidColorBrush RuleBrush =>
            new SolidColorBrush(IsActive ? Color.FromArgb(255, 255, 0, 0) : Color.FromArgb(255, 212, 212, 212));
    }
}
