using Lively.Common.Helpers.Pinvoke;
using Lively.Grpc.Client;
using Lively.UI.Shared.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Media;
using System;
using WinUIEx;

// 如需详细了解 WinUI、WinUI 项目结构以及项目模板，
// 请参阅：http://aka.ms/winui-project-info。

namespace Lively.UI.WinUI.Views.LivelyProperty
{
    /// <summary>
    /// 一个空窗口，可单独使用，也可导航到 Frame 中。
    /// </summary>
    public sealed partial class LivelyPropertiesTray : WindowEx
    {
        public LivelyPropertiesTray(CustomiseWallpaperViewModel viewModel)
        {
            this.InitializeComponent();
            this.SystemBackdrop = new MicaBackdrop();
            this.SetTitleBarBackgroundColors(((SolidColorBrush)App.Current.Resources["SystemControlBackgroundChromeMediumLowBrush"]).Color);

            //将位置设为主屏幕右下角
            var display = App.Services.GetRequiredService<IDisplayManagerClient>().PrimaryMonitor;
            if (display is not null)
            {
                var dpi = NativeMethods.GetDpiForWindow(this.GetWindowHandle());
                var scalingFactor = (float)dpi / 96;
                var width = (int)(375 * scalingFactor);
                var availableHeight = display.WorkingArea.Height * 0.75f;
                var height = (int)Math.Max(300, availableHeight);
                var left = display.WorkingArea.Right - width - 5;
                var top = display.WorkingArea.Bottom - height - 10;
                NativeMethods.SetWindowPos(this.GetWindowHandle(), -2, left, top, width, height, (int)NativeMethods.SetWindowPosFlags.SWP_SHOWWINDOW);
            }

            contentFrame.Navigate(typeof(LivelyPropertiesView), viewModel);
        }
    }
}
