using Lively.Common.Com;
using Lively.Models;
using Lively.Models.Enums;
using Lively.Models.Message;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Lively.Core.Wallpapers
{
    //问题：
    //截屏器无法工作，因为 hwnd 为零。
    //预览壁纸无法工作，因为 hwnd 为零。
    //恢复壁纸无法正常工作，因为 show() 在 core 之前就设置了它！
    public class PictureWinApi : IWallpaper
    {
        private class WinWallpaper
        {
            public WinWallpaper(string deviceId, string filePath)
            {
                DeviceId = deviceId;
                FilePath = filePath;
            }

            public string DeviceId { get; set; }
            public string FilePath { get; set; }
        }

        private readonly DesktopWallpaperPosition desktopScaler;
        private readonly IDesktopWallpaper desktop;
        private readonly List<WinWallpaper> wallpapersToRestore;

        public bool IsExited { get; private set; }

        public bool IsLoaded => true;

        public WallpaperType Category => WallpaperType.picture;

        public LibraryModel Model { get; }

        public IntPtr Handle => IntPtr.Zero;

        public IntPtr InputHandle => IntPtr.Zero;

        public int? Pid => null;

        public DisplayMonitor Screen { get; set; }

        public string LivelyPropertyCopyPath => null;

        private readonly WallpaperArrangement arrangement;
        private readonly string filePath;

        public event EventHandler Exited;
        public event EventHandler Loaded;

        public PictureWinApi(string filePath,
            LibraryModel model,
            DisplayMonitor display,
            WallpaperArrangement arrangement,
            WallpaperScaler scaler = WallpaperScaler.fill)
        {
            //如果操作系统设置中启用，则有过渡动画..
            wallpapersToRestore = new List<WinWallpaper>();
            desktop = (IDesktopWallpaper)new DesktopWallpaperClass();
            //记录系统壁纸..
            if (arrangement == WallpaperArrangement.span)
            {
                for (uint i = 0; i < desktop.GetMonitorDevicePathCount(); i++)
                {
                    var id = desktop.GetMonitorDevicePathAt(i);
                    wallpapersToRestore.Add(new WinWallpaper(id, desktop.GetWallpaper(id)));
                }
            }
            else
            {
                wallpapersToRestore.Add(new WinWallpaper(display.DeviceId, desktop.GetWallpaper(display.DeviceId)));
            }
            //lively 缩放器 != Windows 缩放器
            desktopScaler = scaler switch
            {
                WallpaperScaler.none => DesktopWallpaperPosition.Center,
                WallpaperScaler.fill => DesktopWallpaperPosition.Stretch,
                WallpaperScaler.uniform => DesktopWallpaperPosition.Fit,
                WallpaperScaler.uniformFill => DesktopWallpaperPosition.Fill, //不完全相同，这里 uniform fill 的基准点位于左上角，而 Windows 的位于中心。
                WallpaperScaler.auto => DesktopWallpaperPosition.Fill, //todo
                _ => DesktopWallpaperPosition.Fill,
            };

            this.Model = model;
            this.Screen = display;
            this.filePath = filePath;
            this.arrangement = arrangement;
        }

        public void Pause()
        {
            //无操作
        }

        public void Play()
        {
            //无操作
        }

        public Task ScreenCapture(string filePath)
        {
            throw new NotImplementedException();
        }

        public void SetPlaybackPos(float pos, PlaybackPosType type)
        {
            //无操作
        }

        public void SetScreen(DisplayMonitor display)
        {
            this.Screen = display;
        }

        public void SetVolume(int volume)
        {
            //无操作
        }

        public void SetMute(bool mute)
        {
            //无操作
        }

        public async Task ShowAsync()
        {
            //desktop.Enable();
            desktop.SetPosition(arrangement == WallpaperArrangement.span ? DesktopWallpaperPosition.Span : desktopScaler);
            desktop.SetWallpaper(arrangement == WallpaperArrangement.span ? null : Screen.DeviceId, filePath);

            Loaded?.Invoke(this, EventArgs.Empty);
        }

        public void Close()
        {
            RestoreWallpaper();
            IsExited = true;
            Exited?.Invoke(this, EventArgs.Empty);
        }

        public void Terminate()
        {
            Close();
        }

        //恢复原始壁纸（如果可能。）
        private void RestoreWallpaper()
        {
            /*
            foreach (var item in wallpapersToRestore)
            {
                desktop.SetWallpaper(item.DeviceId, item.FilePath);
            }
            */
        }

        public void SendMessage(IpcMessage obj)
        {
            //无操作
        }

        public void Dispose()
        {
            Terminate();
        }
    }
}
