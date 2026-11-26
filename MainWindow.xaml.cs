using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using ShelteredSE.Core;
using ShelteredSE.Pages;
using Windows.Graphics;

namespace ShelteredSE
{
    public sealed partial class MainWindow : Window
    {
        private string _currentTag = "info";
        private readonly ObservableCollection<NavItem> _nav = new ObservableCollection<NavItem>();

        public MainWindow()
        {
            this.InitializeComponent();

            Title = "Sheltered 存档编辑器";
            AppWindow.Resize(new SizeInt32(1280, 820));

            var csv = Path.Combine(AppContext.BaseDirectory, "Sheltered - Item #.csv");
            App.Session.EnsureItemDatabase(csv);

            BuildNav();

            // 命令行参数：直接打开存档（"打开方式"），以及 --page <tag> 直达指定页面
            var args = Environment.GetCommandLineArgs();
            string file = null;
            string page = null;
            for (int i = 1; i < args.Length; i++)
            {
                if (args[i] == "--page" && i + 1 < args.Length)
                {
                    page = args[++i];
                }
                else if (File.Exists(args[i]))
                {
                    file = args[i];
                }
            }

            if (file != null)
            {
                DispatcherQueue.TryEnqueue(() => LoadFromPath(file));
            }
            if (page != null)
            {
                DispatcherQueue.TryEnqueue(() => SelectNav(page));
            }
        }

        private void SelectNav(string tag)
        {
            foreach (var item in _nav)
            {
                if (item.Tag == tag)
                {
                    NavList.SelectedItem = item;
                    return;
                }
            }
        }

        private IntPtr Handle => WinRT.Interop.WindowNative.GetWindowHandle(this);

        // ---------- 导航 ----------

        private void BuildNav()
        {
            _nav.Add(new NavItem { Index = "01", Title = "信息与保存", Tag = "info" });
            _nav.Add(new NavItem { Index = "02", Title = "存档信息", Tag = "saveinfo" });
            _nav.Add(new NavItem { Index = "03", Title = "物品编辑", Tag = "inventory" });
            _nav.Add(new NavItem { Index = "04", Title = "设施", Tag = "facility" });
            _nav.Add(new NavItem { Index = "05", Title = "角色编辑", Tag = "character" });
            _nav.Add(new NavItem { Index = "06", Title = "存档树", Tag = "tree" });

            NavList.ItemsSource = _nav;
            NavList.SelectedIndex = 0;
        }

        private void NavList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (NavList.SelectedItem is NavItem item)
            {
                foreach (var nav in _nav)
                {
                    nav.IsActive = ReferenceEquals(nav, item);
                }
                Navigate(item.Tag);
            }
        }

        private void Navigate(string tag)
        {
            _currentTag = tag;
            Type pageType = tag switch
            {
                "saveinfo" => typeof(SaveInfoPage),
                "inventory" => typeof(InventoryPage),
                "facility" => typeof(FacilitiesPage),
                "character" => typeof(CharacterPage),
                "tree" => typeof(TreePage),
                _ => typeof(InfoPage)
            };
            ContentFrame.Navigate(pageType);
        }

        private void RefreshCurrentPage()
        {
            Navigate(_currentTag);
        }

        // ---------- 文件操作 ----------

        private async void Open_Click(object sender, RoutedEventArgs e)
        {
            await OpenSaveAsync();
        }

        public async Task OpenSaveAsync()
        {
            var previous = SubtitleText.Text;
            SubtitleText.Text = "正在选择存档文件…";
            await Task.Delay(60);

            var path = FileDialogs.ShowOpen(Handle, "选择 Sheltered 存档文件", "savedata_01.dat");

            if (!string.IsNullOrEmpty(path))
            {
                LoadFromPath(path);
            }
            else
            {
                SubtitleText.Text = previous;
            }
        }

        private void LoadFromPath(string path)
        {
            try
            {
                App.Session.Load(path);
                UpdateHeader();
                SaveButton.IsEnabled = true;
                SaveAsButton.IsEnabled = true;
                RefreshCurrentPage();
            }
            catch (Exception ex)
            {
                _ = ShowDialog("无法打开存档", ex.Message);
            }
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            await SaveAsync(false);
        }

        private async void SaveAs_Click(object sender, RoutedEventArgs e)
        {
            await SaveAsync(true);
        }

        public void SaveCurrent()
        {
            _ = SaveAsync(false);
        }

        private async Task SaveAsync(bool saveAs)
        {
            if (!App.Session.IsLoaded) return;

            string target = App.Session.FilePath;

            if (saveAs || string.IsNullOrEmpty(target))
            {
                var dir = string.IsNullOrEmpty(target) ? null : Path.GetDirectoryName(target);
                target = FileDialogs.ShowSave(Handle, "保存存档文件",
                    Path.GetFileName(target ?? "savedata_01.dat"), dir);
                if (string.IsNullOrEmpty(target)) return;
            }
            else
            {
                // 覆盖原文件前先留一份备份
                try
                {
                    var backup = target + ".bak-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
                    if (!File.Exists(backup)) File.Copy(target, backup, false);
                }
                catch
                {
                    // 备份失败不阻断保存
                }
            }

            try
            {
                App.Session.Save(target);
                await ShowDialog("保存成功", "已写入：\n" + target + "\n\n请回到游戏内重新读档。");
            }
            catch (Exception ex)
            {
                await ShowDialog("保存失败", ex.Message);
            }
        }

        // ---------- 界面状态 ----------

        private void UpdateHeader()
        {
            var path = App.Session.FilePath ?? "";
            SubtitleText.Text = string.IsNullOrEmpty(path)
                ? "未载入存档"
                : Path.GetFileName(path) + "   ·   " + path;
        }

        private async Task ShowDialog(string title, string message)
        {
            var dialog = new ContentDialog
            {
                Title = title,
                Content = new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap },
                CloseButtonText = "知道了",
                XamlRoot = ContentFrame.XamlRoot
            };
            await dialog.ShowAsync();
        }
    }
}
