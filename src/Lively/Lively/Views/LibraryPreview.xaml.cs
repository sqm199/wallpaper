using Lively.Common.Helpers;
using Lively.Common.Helpers.Pinvoke;
using Lively.Core;
using Lively.Extensions;
using Lively.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;

namespace Lively.Views
{
    public partial class LibraryPreview : Window
    {
        private readonly LibraryPreviewViewModel viewModel;

        public LibraryPreview(IWallpaper wallpaper)
        {
            InitializeComponent();
            this.viewModel = App.Services.GetRequiredService<LibraryPreviewViewModel>();
            this.DataContext = viewModel;
            this.viewModel.Wallpaper = wallpaper;
            this.viewModel.OnWindowCloseRequested += ViewModel_OnWindowCloseRequested;
            this.viewModel.LoadModel(wallpaper.Model.LivelyInfo);
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            var source = PresentationSource.FromVisual(this) as HwndSource;
            source.AddHook(WndProc);
        }

        private void ViewModel_OnWindowCloseRequested(object sender, bool success)
        {
            this.DialogResult = success;
            this.Close();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // 更新捕获参数
            viewModel.CapturePosition = PreviewBorder.GetAbsolutePlacement(true);
            viewModel.CaptureArea = PreviewBorder.GetElementPixelSize();

            // 将壁纸窗口句柄附加到边框 UI 元素。
            this.SetProgramToFramework(viewModel.Wallpaper.Handle, PreviewBorder);
            // 重新聚焦窗口以允许键盘输入。
            this.Activate();

            // 在 Window 加载后订阅，以确保框架元素已初始化。
            this.LocationChanged += Window_LocationChanged;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (viewModel.IsProcessing)
            {
                e.Cancel = true;
                return;
            }

            // 将此壁纸窗口与此对话框分离。
            WindowUtil.TrySetParent(viewModel.Wallpaper.Handle, IntPtr.Zero);
            // 移到可见区域之外。
            NativeMethods.SetWindowPos(viewModel.Wallpaper.Handle, 1, -9999, 0, 0, 0, 0x0002);
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                // 如有资源则进行清理。
                viewModel.CancelCommand.Execute(null);
            }
        }

        private void Window_LocationChanged(object sender, EventArgs e)
        {
            // 更新捕获参数
            // 注意：这些调用需要框架元素已初始化。
            viewModel.CapturePosition = PreviewBorder.GetAbsolutePlacement(true);
            viewModel.CaptureArea = PreviewBorder.GetElementPixelSize();
        }

        // 在录制期间阻止窗口调整大小和移动。
        // 参考：https://stackoverflow.com/questions/3419909/how-do-i-lock-a-wpf-window-so-it-can-not-be-moved-resized-minimized-maximized
        public IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == (int)NativeMethods.WM.WINDOWPOSCHANGING && viewModel.IsProcessing)
            {
                var wp = Marshal.PtrToStructure<NativeMethods.WINDOWPOS>(lParam);
                wp.flags |= (int)NativeMethods.SetWindowPosFlags.SWP_NOMOVE | (int)NativeMethods.SetWindowPosFlags.SWP_NOSIZE;
                Marshal.StructureToPtr(wp, lParam, false);
            }
            return IntPtr.Zero;
        }
    }
}
