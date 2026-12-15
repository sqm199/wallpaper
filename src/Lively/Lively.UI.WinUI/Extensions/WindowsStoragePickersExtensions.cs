using Microsoft.UI.Xaml;
using System;
using System.Runtime.InteropServices;
using Windows.Storage.Pickers;
using WinRT;

namespace Lively.UI.WinUI.Extensions
{
    //参考：https://github.com/microsoft/microsoft-ui-xaml/issues/4100
    public static class WindowsStoragePickersExtensions
    {
        [ComImport]
        [Guid("3E68D4BD-7135-4D10-8018-9FB6D9F33FA1")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        public interface IInitializeWithWindow
        {
            void Initialize(nint hwnd);
        }
        [ComImport]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        [Guid("EECDBF0E-BAE9-4CB6-A68E-9598E1CB57BB")]
        internal interface IWindowNative
        {
            nint WindowHandle { get; }
        }

        /// <summary>
        /// 为此 <see cref="FileOpenPicker"/> 设置所有者窗口。在 WinUI for Desktop 中运行时需要这样做。
        /// </summary>
        public static void SetOwnerWindow(this FileOpenPicker picker, Window window)
        {
            SetOwnerWindow(picker.As<IInitializeWithWindow>(), window);
        }

        /// <summary>
        /// 为此 <see cref="FileSavePicker"/> 设置所有者窗口。在 WinUI for Desktop 中运行时需要这样做。
        /// </summary>
        public static void SetOwnerWindow(this FileSavePicker picker, Window window)
        {
            SetOwnerWindow(picker.As<IInitializeWithWindow>(), window);
        }

        /// <summary>
        /// 为此 <see cref="FolderPicker"/> 设置所有者窗口。在 WinUI for Desktop 中运行时需要这样做。
        /// </summary>
        public static void SetOwnerWindow(this FolderPicker picker, Window window)
        {
            SetOwnerWindow(picker.As<IInitializeWithWindow>(), window);
        }

        private static void SetOwnerWindow(IInitializeWithWindow picker, Window window)
        {
            // 参见 https://github.com/microsoft/microsoft-ui-xaml/issues/4100#issuecomment-774346918
            picker.Initialize(window.As<IWindowNative>().WindowHandle);
        }
    }
}