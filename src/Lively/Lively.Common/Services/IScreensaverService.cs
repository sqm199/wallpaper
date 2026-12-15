using System;
using System.Threading.Tasks;

namespace Lively.Common.Services
{
    public interface IScreensaverService
    {
        ScreensaverApplyMode Mode { get; }
        bool IsRunning { get; }

        void CreatePreview(IntPtr hwnd);
        Task StartAsync(bool isFadeIn);
        Task StopAsync();

        event EventHandler Stopped;
    }

    public enum ScreensaverApplyMode
    {
        /// <summary>
        /// 创建一个新的正在运行的壁纸进程。<bt>
        /// 这是唯一支持运行与壁纸不同屏幕保护程序的模式。</bt>
        /// </summary>
        process,
        /// <summary>
        /// 使用 DwmThumnail API。<br>
        /// 在 Windows 屏幕保护程序模式下不起作用。</br>
        /// </summary>
        dwmThumbnail,
    }
}