using Microsoft.UI.Xaml;
using ShelteredSE.Core;

namespace ShelteredSE
{
    public partial class App : Application
    {
        /// <summary>全局共享的存档会话。</summary>
        public static SaveSession Session { get; } = new SaveSession();

        /// <summary>主窗口引用，供页面调用文件操作。</summary>
        public static MainWindow MainWindowInstance { get; private set; }

        private Window _window;

        public App()
        {
            this.InitializeComponent();
        }

        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            _window = new MainWindow();
            MainWindowInstance = (MainWindow)_window;
            _window.Activate();
        }
    }
}
