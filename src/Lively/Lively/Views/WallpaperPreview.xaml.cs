using Lively.Common.Helpers;
using Lively.Common.Helpers.Pinvoke;
using Lively.Common.Services;
using Lively.Core;
using Lively.Extensions;
using Lively.Factories;
using Lively.Models;
using Lively.Models.Enums;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;

namespace Lively.Views
{
    public partial class WallpaperPreview : Window
    {
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();
        private readonly LibraryModel model;
        private readonly DisplayMonitor display;
        private readonly WallpaperArrangement arrangement;
        private readonly TaskCompletionSource loadingTaskCompletionSource = new();
        private IWallpaper wallpaper;
        private bool _isInitialized = false;

        private readonly IWallpaperPluginFactory wallpaperFactory;
        private readonly IUserSettingsService userSettings;

        public WallpaperPreview(LibraryModel model,
            DisplayMonitor display,
            WallpaperArrangement arrangement,
            bool isAutoLoad = true)
        {
            userSettings = App.Services.GetRequiredService<IUserSettingsService>();
            wallpaperFactory = App.Services.GetRequiredService<IWallpaperPluginFactory>();
            this.model = model;
            this.display = display;
            this.arrangement = arrangement;

            InitializeComponent();
            this.Title = model.Title;

            if (isAutoLoad)
                _ = LoadWallpaperAsync();
        }

        public async Task LoadWallpaperAsync()
        {
            if (_isInitialized)
                return;

            try
            {
                await loadingTaskCompletionSource.Task;
                wallpaper = wallpaperFactory.CreateWallpaper(model,
                    display,
                    arrangement,
                    isWindowed: true);
                await wallpaper.ShowAsync();

                //将壁纸窗口句柄 (hwnd) 附加到边框 UI 元素。
                this.SetProgramToFramework(wallpaper.Handle, PreviewBorder);
                //修复高 DPI 屏幕下壁纸重叠窗口边框的问题。
                this.Width += 1;
            }
            catch (Exception e)
            {
                Logger.Error(e.ToString());
            }
            finally
            {
                //允许关闭。
                _isInitialized = true;
                LoadingPanel.Visibility = Visibility.Collapsed;
            }
        }

        public void SetWallpaperVolume(int volume)
        {
            wallpaper?.SetVolume(volume);
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            loadingTaskCompletionSource.TrySetResult();
        }

        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (wallpaper is null)
                return;

            var item = PreviewBorder.GetAbsolutePlacement(true);
            NativeMethods.POINT pts = new NativeMethods.POINT() { X = (int)item.Left, Y = (int)item.Top };
            if (NativeMethods.ScreenToClient(new WindowInteropHelper(this).Handle, ref pts))
            {
                NativeMethods.SetWindowPos(wallpaper.Handle, 1, pts.X, pts.Y, (int)item.Width, (int)item.Height, 0 | 0x0010);
            }
            this.Title = $"{(int)item.Width}x{(int)item.Height} - {model.Title}";
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!_isInitialized)
            {
                e.Cancel = true;
                return;
            }

            if (wallpaper is null)
                return;

            //将此壁纸窗口从当前对话框分离。
            WindowUtil.TrySetParent(wallpaper.Handle, IntPtr.Zero);
            wallpaper.Close();
            wallpaper.Dispose();
        }
    }
}
