using Lively.Models;
using Lively.Models.Enums;
using Lively.Models.Message;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Lively.Core
{
    public interface IDesktopCore : IDisposable
    {
        IntPtr DesktopWorkerW { get; }
        /// <summary>
        /// 正在运行的壁纸。
        /// </summary>
        ReadOnlyCollection<IWallpaper> Wallpapers { get; }
        void CloseAllWallpapers();
        void CloseWallpaper(LibraryModel wp);
        void CloseWallpaper(DisplayMonitor display);
        void CloseWallpaper(WallpaperType type);
        Task ResetWallpaperAsync();
        Task RestartWallpaper();
        Task RestartWallpaper(DisplayMonitor display);
        void RestoreWallpaper();
        void SendMessageWallpaper(string info_path, IpcMessage msg);
        void SendMessageWallpaper(DisplayMonitor display, string info_path, IpcMessage msg);
        Task SetWallpaperAsync(LibraryModel wallpaper, DisplayMonitor display);

        // 屏幕保护程序
        void StartScreensaverIdleTimer(uint idleTime);
        void StopScreensaverIdleTimer();

        /// <summary>
        /// 壁纸已设置/移除。
        /// </summary>
        public event EventHandler WallpaperChanged;
        /// <summary>
        /// 壁纸核心发生错误。
        /// </summary>
        public event EventHandler<Exception> WallpaperError;
        /// <summary>
        /// 壁纸核心服务已重启。
        /// </summary>
        public event EventHandler WallpaperReset;
    }
}