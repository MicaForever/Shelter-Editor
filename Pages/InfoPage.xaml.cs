using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace ShelteredSE.Pages
{
    public sealed partial class InfoPage : Page
    {
        /// <summary>内容区宽度（DIP）超过该值时，色块移到概览右侧。</summary>
        private const double WideThreshold = 860;

        private bool? _isWide;

        public InfoPage()
        {
            this.InitializeComponent();
            SaveButton.IsEnabled = App.Session.IsLoaded;
        }

        private async void Open_Click(object sender, RoutedEventArgs e)
        {
            if (App.MainWindowInstance != null)
            {
                await App.MainWindowInstance.OpenSaveAsync();
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            App.MainWindowInstance?.SaveCurrent();
        }

        private void Page_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            // 页面宽度 = 窗口宽度减去左侧导航，直接用页面自身尺寸判断
            bool wide = e.NewSize.Width >= WideThreshold;
            if (_isWide == wide) return;
            _isWide = wide;

            if (wide)
            {
                Grid.SetColumn(PosterBlock, 1);
                Grid.SetRow(PosterBlock, 0);
                PosterBlock.Width = 320;
                PosterBlock.Margin = new Thickness(40, 0, 0, 0);
                PosterBlock.Padding = new Thickness(32);
                PosterBlock.HorizontalAlignment = HorizontalAlignment.Stretch;
            }
            else
            {
                Grid.SetColumn(PosterBlock, 0);
                Grid.SetRow(PosterBlock, 1);
                PosterBlock.Width = double.NaN;
                PosterBlock.Margin = new Thickness(0, 48, 0, 0);
                PosterBlock.Padding = new Thickness(48);
                PosterBlock.HorizontalAlignment = HorizontalAlignment.Left;
            }
        }
    }
}
