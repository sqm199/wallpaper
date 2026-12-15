using Lively.Common;
using Lively.Common.Com;
using Lively.Common.Exceptions;
using Lively.Common.Extensions;
using Lively.Common.Factories;
using Lively.Common.Helpers;
using Lively.Common.Helpers.Pinvoke;
using Lively.Common.Helpers.Shell;
using Lively.Common.Services;
using Lively.Core.Display;
using Lively.Core.Suspend;
using Lively.Core.Watchdog;
using Lively.Extensions;
using Lively.Factories;
using Lively.Helpers;
using Lively.Models;
using Lively.Models.Enums;
using Lively.Models.Message;
using Lively.Views.WindowMsg;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using WinEventHook;
using Timer = System.Timers.Timer;

namespace Lively.Core
{
    public class WinDesktopCore : IDesktopCore
    {
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();
        private readonly SemaphoreSlim semaphoreSlimWallpaperLoadingLock = new(1, 1);
        private readonly List<IWallpaper> wallpapers = new(2);
        public ReadOnlyCollection<IWallpaper> Wallpapers => wallpapers.AsReadOnly();
        private IntPtr workerW, progman, shellDLL_DefView, original_WorkerW;
        public IntPtr DesktopWorkerW => workerW;
        private bool disposedValue;
        private bool isRaisedDesktopWithLayeredShellView;
        /// <summary>
        /// 将壁纸设置为 WorkerW 的子窗口。
        /// </summary>
        private readonly bool isWorkerWParent;
        private readonly List<WallpaperLayoutModel> wallpapersDisconnected = [];

        private int prevExplorerPid = GetTaskbarExplorerPid();
        private DateTime prevExplorerCrashTime = DateTime.MinValue;

        public event EventHandler<Exception> WallpaperError;
        public event EventHandler WallpaperChanged;
        public event EventHandler WallpaperReset;

        // 屏幕保护程序
        private readonly Timer screensaverIdleTimer = new();
        private readonly uint screensaverIdleCheckTime = 30000;
        private uint screensaverIdleWaitTime = 300000;

        private readonly IUserSettingsService userSettings;
        private readonly IWallpaperPluginFactory wallpaperFactory;
        private readonly IWallpaperLibraryFactory wallpaperLibraryFactory;
        private readonly ITransparentTbService ttbService;
        private readonly IWatchdogService watchdog;
        private readonly IPlayback playback;
        private readonly IScreensaverService screensaver;
        private readonly RawInputMsgWindow rawInput;
        private readonly WndProcMsgWindow WndProc;
        private readonly IDisplayManager displayManager;
        private readonly WindowEventHook workerWHook;

        public WinDesktopCore(IUserSettingsService userSettings,
            IDisplayManager displayManager,
            ITransparentTbService ttbService,
            IPlayback playback,
            IScreensaverService screensaver,
            IWatchdogService watchdog,
            RawInputMsgWindow rawInput,
            WndProcMsgWindow wndProc,
            //IScreensaverService screensaver,
            IWallpaperPluginFactory wallpaperFactory,
            IWallpaperLibraryFactory wallpaperLibraryFactory)
        {
            this.userSettings = userSettings;
            this.displayManager = displayManager;
            this.ttbService = ttbService;
            this.watchdog = watchdog;
            this.playback = playback;
            this.rawInput = rawInput;
            this.WndProc = wndProc;
            this.screensaver = screensaver;
            this.wallpaperFactory = wallpaperFactory;
            this.wallpaperLibraryFactory = wallpaperLibraryFactory;

            if (App.IsExclusiveScreensaverMode)
                return;

            if (SystemParameters.HighContrast)
                Logger.Warn("Highcontrast mode detected, some functionalities may not work properly.");

            // 设置用户对壁纸分层的偏好。
            isWorkerWParent = userSettings.Settings.IsWorkerWParent;

            SystemEvents.SessionSwitch += SystemEvents_SessionSwitch;
            this.displayManager.DisplayUpdated += DisplaySettingsChanged_Hwnd;
            this.WndProc.TaskbarCreated += WndProc_TaskbarCreated;
            this.WallpaperChanged += SetupDesktop_WallpaperChanged;
            this.playback.WallpaperControlChanged += Playback_WallpaperControlChanged;
            this.rawInput.MouseMoveRaw += RawInput_MouseMoveRaw;
            this.rawInput.MouseDownRaw += RawInput_MouseDownRaw;
            this.rawInput.MouseUpRaw += RawInput_MouseUpRaw;
            this.rawInput.KeyboardClickRaw += RawInput_KeyboardClickRaw;
            this.screensaverIdleTimer.Elapsed += ScreensaverIdleTimer_Elapsed;

            // 初始化桌面并更新句柄。
            SetupDesktopLayer();

            try
            {
                if (workerW != IntPtr.Zero)
                {
                    Logger.Info("Hooking WorkerW events..");
                    var dwThreadId = NativeMethods.GetWindowThreadProcessId(workerW, out int dwProcessId);
                    workerWHook = new WindowEventHook(WindowEvent.EVENT_OBJECT_DESTROY);
                    workerWHook.HookToThread(dwThreadId);
                    workerWHook.EventReceived += WorkerWHook_EventReceived;
                }
                else
                {
                    Logger.Error("Failed to initialize Core, WorkerW is NULL");
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"WorkerW hook failed: {ex.Message}");
            }

            // 屏幕保护程序
            screensaverIdleTimer.Interval = screensaverIdleCheckTime;
            if (userSettings.Settings.ScreensaverIdleDelay != ScreensaverIdleTime.none)
                StartScreensaverIdleTimer(userSettings.Settings.ScreensaverIdleDelay.ToMilliseconds());
        }

        private void SetupDesktopLayer()
        {
            Logger.Info($"Initializing WorkerW");

            // 更新 Program Manager
            progman = DesktopUtil.GetProgman();

            /*
            Microsoft:
            随着 Windows 的演进以帮助提供最佳的客户体验，我们改变了 Windows 中
            背景的渲染方式，以支持 Windows Insider 中宣布的 HDR 背景等新场景。

            当桌面从列表视图窗口中分离出来（即“提升的桌面”）时，我们不再
            创建多个顶层 HWND 来支持此场景。相反，顶层
            "Progman" 窗口现在使用 WS_EX_NOREDIRECTIONBITMAP 创建（因此该窗口完全没有
            GDI 内容），并且 shell 的 DefView 子窗口是一个 WS_EX_LAYERED 子窗口。
            当桌面被提升时，我们创建一个 WorkerW 子窗口，其 z 顺序位于
            DefView 之下，用于渲染壁纸。DefView 窗口将基本透明地绘制，
            只显示图标和文本。

            如果你的应用程序强制使用“提升的桌面”状态，它现在需要创建自己的
            WS_EX_LAYERED 子 HWND，其 z 顺序位于 DefView 窗口之下但在 WorkerW
            窗口之上。此窗口最好是使用 SetLayeredWindowAttributes(bAlpha=0xFF) 的窗口，
            这样你就可以对其进行 DX blt 呈现而不会遇到性能问题。
            */
            isRaisedDesktopWithLayeredShellView = WindowUtil.HasExtendedStyle(progman, NativeMethods.WindowStyles.WS_EX_NOREDIRECTIONBITMAP);
            if (isRaisedDesktopWithLayeredShellView)
                Logger.Info($"Raised desktop with layered ShellView detected.");

            // 向 Progman 发送 0x052C。此消息指示 Progman 在桌面图标后面
            // 生成一个 WorkerW。如果它已经存在，则不会发生
            // 任何操作。
            NativeMethods.SendMessageTimeout(progman,
                                   0x052C,
                                   new IntPtr(0xD),
                                   new IntPtr(0x1),
                                   NativeMethods.SendMessageTimeoutFlags.SMTO_NORMAL,
                                   1000,
                                   out _);

            // Spy++ 输出
            // .....
            // 0x00010190 "" WorkerW
            //   ...
            //   0x000100EE "" SHELLDLL_DefView
            //     0x000100F0 "FolderView" SysListView32
            // 0x00100B8A "" WorkerW       <-- 这就是我们要找的 WorkerW 实例！
            // 0x000100EC "Program Manager" Progman
            // 我们枚举所有窗口，直到找到一个将 SHELLDLL_DefView
            // 作为子窗口的窗口。
            // 如果找到该窗口，我们取其下一个同级窗口并赋值给 workerw。
            NativeMethods.EnumWindows(new NativeMethods.EnumWindowsProc((tophandle, topparamhandle) =>
            {
                IntPtr p = NativeMethods.FindWindowEx(tophandle,
                                            IntPtr.Zero,
                                            "SHELLDLL_DefView",
                                            IntPtr.Zero);

                if (p != IntPtr.Zero)
                {
                    // 获取当前窗口之后的 WorkerW 窗口。
                    workerW = NativeMethods.FindWindowEx(IntPtr.Zero,
                                                    tophandle,
                                                    "WorkerW",
                                                    IntPtr.Zero);
                    shellDLL_DefView = p;
                }

                return true;
            }), IntPtr.Zero);

            if (isRaisedDesktopWithLayeredShellView)
            {
                // Spy++ 输出
                // 0x000100EC "Program Manager" Progman
                //   0x000100EE "" SHELLDLL_DefView
                //     0x000100F0 "FolderView" SysListView32
                //   0x00100B8A "" WorkerW       <-- 这就是我们要找的 WorkerW 实例！
                workerW = NativeMethods.FindWindowEx(progman,
                                                IntPtr.Zero,
                                                "WorkerW",
                                                IntPtr.Zero);
            }

            if (IsWindows7)
            {
                // 这应该能修复壁纸消失的问题。
                if (!workerW.Equals(progman))
                    NativeMethods.ShowWindow(workerW, (uint)0);

                // 此处假定 WorkerW 就是 progman。
                workerW = progman;
            }

            // 用于检查桌面是否在前台。
            original_WorkerW = DesktopUtil.GetDesktopWorkerW();

            Logger.Info($"WorkerW initialized {workerW}");
            WallpaperReset?.Invoke(this, EventArgs.Empty);
        }

        private async void WorkerWHook_EventReceived(object sender, WinEventHookEventArgs e)
        {
            if (e.WindowHandle != workerW || e.EventType != WindowEvent.EVENT_OBJECT_DESTROY)
                return;

            // 是否应该验证新 workerW 的线程并重新附加钩子？
            Logger.Error("WorkerW destroyed.");
            if (isRaisedDesktopWithLayeredShellView && !isWorkerWParent)
            {
                SetupDesktopLayer();

                var windowFlags = (int)(NativeMethods.SetWindowPosFlags.SWP_NOMOVE |
                    NativeMethods.SetWindowPosFlags.SWP_NOSIZE |
                    NativeMethods.SetWindowPosFlags.SWP_NOACTIVATE);

                foreach (var item in wallpapers)
                {
                    NativeMethods.SetWindowPos(item.Handle,
                        (int)shellDLL_DefView,
                        0,
                        0,
                        0,
                        0,
                        windowFlags);
                }
                EnsureWorkerWZOrder();
            }
            else
            {
                await ResetWallpaperAsync();
            }
        }

        /// <summary>
        /// 根据布局用户设置设置给定的壁纸。
        /// </summary>
        public async Task SetWallpaperAsync(LibraryModel wallpaper, DisplayMonitor display)
        {
            await semaphoreSlimWallpaperLoadingLock.WaitAsync();

            try
            {
                Logger.Info($"Setting wallpaper: {wallpaper.Title} | {wallpaper.FilePath}");

                // 验证壁纸安装文件夹之外的文件是否存在
                var fileExists = !wallpaper.LivelyInfo.IsAbsolutePath || wallpaper.LivelyInfo.Type.IsOnlineWallpaper() || File.Exists(wallpaper.FilePath);
                if (!fileExists)
                {
                    Logger.Info($"Skipping wallpaper, file {wallpaper.LivelyInfo.FileName} not found.");
                    WallpaperError?.Invoke(this, new WallpaperNotFoundException($"{Properties.Resources.TextFileNotFound}\n{wallpaper.LivelyInfo.FileName}"));
                    WallpaperChanged?.Invoke(this, EventArgs.Empty);
                    return;
                }

                if (!watchdog.IsRunning)
                    watchdog.Start();

                IWallpaper currentWallpaper = null;
                try
                {
                    switch (userSettings.Settings.WallpaperArrangement)
                    {
                        case WallpaperArrangement.per:
                            {
                                // WebView2 可以根据 UserData 文件夹在多个实例之间共享渲染进程。
                                // 有时这会因为当前壁纸（？）导致渲染进程以暂停状态启动，
                                // 从而引发壁纸启动问题。为了安全起见，我们先关闭现有壁纸。
                                // 有关更多详细信息，请参阅 IWebView2UserDataFactory。
                                CloseWallpaper(display, fireEvent: false);

                                currentWallpaper = wallpaperFactory.CreateWallpaper(wallpaper, display, userSettings.Settings.WallpaperArrangement);
                                currentWallpaper.Exited += Wallpaper_Exited;
                                currentWallpaper.Loaded += Wallpaper_Loaded;
                                await currentWallpaper.ShowAsync();

                                if (!TrySetWallpaperPerScreen(currentWallpaper.Handle, currentWallpaper.Screen))
                                    Logger.Error("Failed to set wallpaper as child of WorkerW");

                                // 重新加载，以防页面未处理大小调整事件
                                if (currentWallpaper.Category.IsWebWallpaper())
                                    currentWallpaper.SetPlaybackPos(0, PlaybackPosType.absolutePercent);

                                if (currentWallpaper.Pid is int pid)
                                    watchdog.Add(pid);

                                wallpapers.Add(currentWallpaper);
                            }
                            break;
                        case WallpaperArrangement.span:
                            {
                                CloseAllWallpapers(fireEvent: false);

                                currentWallpaper = wallpaperFactory.CreateWallpaper(wallpaper, display, userSettings.Settings.WallpaperArrangement);
                                currentWallpaper.Exited += Wallpaper_Exited;
                                currentWallpaper.Loaded += Wallpaper_Loaded;
                                await currentWallpaper.ShowAsync();

                                if (!TrySetWallpaperSpanScreen(currentWallpaper.Handle))
                                    Logger.Error("Failed to set wallpaper as child of WorkerW");

                                if (currentWallpaper.Category.IsWebWallpaper())
                                    currentWallpaper.SetPlaybackPos(0, PlaybackPosType.absolutePercent);

                                if (currentWallpaper.Pid is int pid)
                                    watchdog.Add(pid);

                                wallpapers.Add(currentWallpaper);
                            }
                            break;
                        case WallpaperArrangement.duplicate:
                            {
                                CloseAllWallpapers(false);

                                foreach (var item in displayManager.DisplayMonitors)
                                {
                                    currentWallpaper = wallpaperFactory.CreateWallpaper(wallpaper, item, userSettings.Settings.WallpaperArrangement);
                                    currentWallpaper.Exited += Wallpaper_Exited;
                                    currentWallpaper.Loaded += Wallpaper_Loaded;
                                    await currentWallpaper.ShowAsync();

                                    if (!TrySetWallpaperPerScreen(currentWallpaper.Handle, currentWallpaper.Screen))
                                        Logger.Error("Failed to set wallpaper as child of WorkerW");

                                    if (currentWallpaper.Category.IsWebWallpaper())
                                        currentWallpaper.SetPlaybackPos(0, PlaybackPosType.absolutePercent);

                                    if (currentWallpaper.Pid is int pid)
                                        watchdog.Add(pid);

                                    wallpapers.Add(currentWallpaper);
                                }

                                // 同步播放位置和音频
                                foreach (var item in wallpapers)
                                {
                                    if (!item.Screen.IsPrimary)
                                    {
                                        Logger.Info($"Disabling audio track on screen {item.Screen.DeviceName} (duplicate.)");
                                        item.SetMute(true);
                                    }
                                    item.SetPlaybackPos(0, PlaybackPosType.absolutePercent);
                                }
                            }
                            break;
                    }
                    WallpaperChanged?.Invoke(this, EventArgs.Empty);
                }
                catch (WallpaperPluginFactory.MsixNotAllowedException ex1)
                {
                    Logger.Error(ex1);
                    WallpaperError?.Invoke(this, new WallpaperPluginNotFoundException(ex1.Message));
                    WallpaperChanged?.Invoke(this, EventArgs.Empty);

                    currentWallpaper?.Dispose();
                }
                catch (Win32Exception ex2)
                {
                    Logger.Error(ex2);
                    if (ex2.NativeErrorCode == 2) //ERROR_FILE_NOT_FOUND
                        WallpaperError?.Invoke(this, new WallpaperPluginNotFoundException(ex2.Message));
                    else
                        WallpaperError?.Invoke(this, ex2);
                    WallpaperChanged?.Invoke(this, EventArgs.Empty);

                    currentWallpaper?.Dispose();
                }
                catch (Exception ex3)
                {
                    Logger.Error(ex3);
                    WallpaperError?.Invoke(this, ex3);
                    WallpaperChanged?.Invoke(this, EventArgs.Empty);

                    currentWallpaper?.Dispose();
                }
            }
            finally
            {
                semaphoreSlimWallpaperLoadingLock.Release();
            }
        }

        private async void Wallpaper_Loaded(object sender, EventArgs e)
        {
            await SetDesktopPictureOrLockscreen(sender as IWallpaper);
        }

        private void Wallpaper_Exited(object sender, EventArgs e)
        {
            RefreshDesktop();
        }

        private async Task SetDesktopPictureOrLockscreen(IWallpaper wallpaper)
        {
            //计算平均颜色时只考虑主屏幕
            var thumbRequiredAvgColor = (userSettings.Settings.SystemTaskbarTheme == TaskbarTheme.wallpaper || userSettings.Settings.SystemTaskbarTheme == TaskbarTheme.wallpaperFluent)
                && (!displayManager.IsMultiScreen() || userSettings.Settings.WallpaperArrangement == WallpaperArrangement.span || wallpaper.Screen.IsPrimary);
            if (userSettings.Settings.DesktopAutoWallpaper || thumbRequiredAvgColor)
            {
                try
                {
                    // 桌面桥重定向对 IDesktopWallpaper COM/SystemParametersInfo 无效。
                    var resolvedScreenshotDir = PackageUtil.ValidateAndResolvePath(Constants.CommonPaths.ScreenshotDir);
                    var imgPath = Path.Combine(resolvedScreenshotDir, Path.GetRandomFileName() + ".jpg");
                    await wallpaper.ScreenCapture(imgPath);

                    //设置任务栏的强调色..
                    if (thumbRequiredAvgColor)
                    {
                        try
                        {
                            var color = await Task.Run(() => ttbService.GetAverageColor(imgPath));
                            ttbService.SetAccentColor(color);
                        }
                        catch (Exception ie1)
                        {
                            Logger.Error($"Failed to set taskbar accent: {ie1.Message}");
                        }
                    }

                    //设置桌面图片壁纸..
                    if (userSettings.Settings.DesktopAutoWallpaper)
                    {
                        if (true)//displayManager.IsMultiScreen())
                        {
                            //有过渡动画..
                            var desktop = (IDesktopWallpaper)new DesktopWallpaperClass();
                            DesktopWallpaperPosition scaler = DesktopWallpaperPosition.Fill;
                            switch (userSettings.Settings.WallpaperScaling)
                            {
                                case WallpaperScaler.none:
                                    scaler = DesktopWallpaperPosition.Center;
                                    break;
                                case WallpaperScaler.fill:
                                    scaler = DesktopWallpaperPosition.Stretch;
                                    break;
                                case WallpaperScaler.uniform:
                                    scaler = DesktopWallpaperPosition.Fit;
                                    break;
                                case WallpaperScaler.uniformFill:
                                    //不完全相同，Lively 的 uniform fill 枢轴在左上角，而 Windows 的在中心。
                                    scaler = DesktopWallpaperPosition.Fill;
                                    break;
                            }
                            desktop.SetPosition(userSettings.Settings.WallpaperArrangement == WallpaperArrangement.span ? DesktopWallpaperPosition.Span : scaler);
                            desktop.SetWallpaper(userSettings.Settings.WallpaperArrangement == WallpaperArrangement.span ? null : wallpaper.Screen.DeviceId, imgPath);
                        }
                        else
                        {
                            //无过渡动画..
                            _ = NativeMethods.SystemParametersInfo(NativeMethods.SPI_SETDESKWALLPAPER,
                                0,
                                imgPath,
                                NativeMethods.SPIF_UPDATEINIFILE | NativeMethods.SPIF_SENDWININICHANGE);
                        }
                    }
                }
                catch (Exception ie2)
                {
                    Logger.Error($"Failed to set lockscreen/desktop wallpaper: {ie2.Message}");
                }
            }
        }

        /// <summary>
        /// 计算窗口相对于父 workerw 句柄的位置，并将其设置为该父窗口的子窗口。
        /// </summary>
        /// <param name="handle">要添加为壁纸的进程的窗口句柄</param>
        /// <param name="display">要发送壁纸的目标显示器的显示字符串。</param>
        private bool TrySetWallpaperPerScreen(IntPtr handle, DisplayMonitor targetDisplay)
        {
            Logger.Info($"Sending wallpaper(Screen): {targetDisplay.DeviceName} | {targetDisplay.Bounds}");

            var prct = new NativeMethods.RECT();
            //将壁纸全屏定位到对应的显示器。
            if (!NativeMethods.SetWindowPos(
                handle,
                1,
                targetDisplay.Bounds.X,
                targetDisplay.Bounds.Y,
                (targetDisplay.Bounds.Width),
                (targetDisplay.Bounds.Height),
                (int)NativeMethods.SetWindowPosFlags.SWP_NOACTIVATE))
            {
                Logger.Info(LogUtil.GetWin32Error("Failed to set perscreen wallpaper(1)"));
            }

            NativeMethods.MapWindowPoints(handle, workerW, ref prct, 2);
            var success = TryAttachToDesktop(handle);

            //将壁纸窗口相对于新的父窗口（workerw）定位。
            if (!NativeMethods.SetWindowPos(handle,
                1,
                prct.Left,
                prct.Top,
                (targetDisplay.Bounds.Width),
                (targetDisplay.Bounds.Height),
                (int)(NativeMethods.SetWindowPosFlags.SWP_NOACTIVATE | NativeMethods.SetWindowPosFlags.SWP_NOZORDER)))
            {
                Logger.Info(LogUtil.GetWin32Error("Failed to set perscreen wallpaper(2)"));
            }
            RefreshDesktop();
            return success;
        }

        /// <summary>
        /// 将壁纸跨所有屏幕显示。
        /// </summary>
        private bool TrySetWallpaperSpanScreen(IntPtr handle)
        {
            //获取生成的 workerw 矩形数据。
            NativeMethods.GetWindowRect(workerW, out NativeMethods.RECT prct);
            var success = TryAttachToDesktop(handle);

            //将壁纸填充到整个 workerw 区域。
            Logger.Info($"Sending wallpaper(Span): ({prct.Left}, {prct.Top}, {prct.Right - prct.Left}, {prct.Bottom - prct.Top}).");
            if (!NativeMethods.SetWindowPos(handle,
                                            1,
                                            0,
                                            0,
                                            prct.Right - prct.Left,
                                            prct.Bottom - prct.Top,
                                            (int)(NativeMethods.SetWindowPosFlags.SWP_NOACTIVATE | NativeMethods.SetWindowPosFlags.SWP_NOZORDER)))
            {
                Logger.Info(LogUtil.GetWin32Error("Failed to set span wallpaper"));
            }
            RefreshDesktop();
            return success;
        }

        /// <summary>
        /// 重置 workerw。
        /// </summary>
        public async Task ResetWallpaperAsync()
        {
            await semaphoreSlimWallpaperLoadingLock.WaitAsync();

            try
            {
                Logger.Info("Restarting wallpaper service..");
                // 复制现有的壁纸
                var originalWallpapers = Wallpapers.ToList();
                CloseAllWallpapers(false);
                // 重启 workerw
                SetupDesktopLayer();
                if (workerW == IntPtr.Zero)
                {
                    Logger.Info("Retry creating WorkerW after delay..");
                    await Task.Delay(500);
                    SetupDesktopLayer();
                }
                foreach (var item in originalWallpapers)
                {
                    _ = SetWallpaperAsync(item.Model, item.Screen);
                    if (userSettings.Settings.WallpaperArrangement == WallpaperArrangement.duplicate)
                        break;
                }
            }
            finally
            {
                semaphoreSlimWallpaperLoadingLock.Release();
            }
        }

        public async Task RestartWallpaper()
        {
            // 复制现有的壁纸
            var originalWallpapers = Wallpapers.ToList();
            CloseAllWallpapers(false);
            foreach (var item in originalWallpapers)
            {
                await SetWallpaperAsync(item.Model, item.Screen);
                if (userSettings.Settings.WallpaperArrangement == WallpaperArrangement.duplicate)
                    break;
            }

        }

        public async Task RestartWallpaper(DisplayMonitor display)
        {
            // 复制现有的壁纸
            var originalWallpapers = Wallpapers.Where(x => x.Screen.Equals(display)).ToList();
            CloseWallpaper(display, false);
            foreach (var item in originalWallpapers)
            {
                await SetWallpaperAsync(item.Model, item.Screen);
                if (userSettings.Settings.WallpaperArrangement == WallpaperArrangement.duplicate)
                    break;
            }

        }

        private void SetupDesktop_WallpaperChanged(object sender, EventArgs e)
        {
            SaveWallpaperLayout();
        }

        readonly object layoutWriteLock = new object();
        private void SaveWallpaperLayout()
        {
            lock (layoutWriteLock)
            {
                userSettings.WallpaperLayout.Clear();
                wallpapers.ForEach(wallpaper =>
                {
                    userSettings.WallpaperLayout.Add(new WallpaperLayoutModel(
                            (DisplayMonitor)wallpaper.Screen,
                            wallpaper.Model.LivelyInfoFolderPath));
                });
                if (userSettings.Settings.WallpaperArrangement == WallpaperArrangement.per)
                {
                    userSettings.WallpaperLayout.AddRange(wallpapersDisconnected);
                }
                /*
                layout.AddRange(wallpapersDisconnected.Except(wallpapersDisconnected.FindAll(
                    layout => Wallpapers.FirstOrDefault(wp => ScreenHelper.ScreenCompare(layout.LivelyScreen, wp.GetScreen(), DisplayIdentificationMode.deviceId)) != null)));
                */
                try
                {
                    userSettings.Save<List<WallpaperLayoutModel>>();
                }
                catch (Exception e)
                {
                    Logger.Error(e.ToString());
                }
            }
        }

        private async void DisplaySettingsChanged_Hwnd(object sender, EventArgs e)
        {
            // 此处调用 SetWallpaperAsync() 但未等待，因此应该没问题。
            // 唯一可能发生死锁的情况是两个方法同时执行，而这不太可能。
            // 如需要，可为所有信号量调用的 WaitAsync() 添加超时。
            await semaphoreSlimWallpaperLoadingLock.WaitAsync();
            try
            {
                using (playback.DeferPlayback())
                {
                    Logger.Info("Display settings changed, screen(s):");
                    displayManager.DisplayMonitors.ToList().ForEach(x => Logger.Info(x.DeviceName + " " + x.Bounds));
                    RefreshWallpaper();
                    RestoreDisconnectedWallpapers();
                    EnsureWorkerWZOrder();
                }
            }
            finally
            {
                semaphoreSlimWallpaperLoadingLock.Release();
            }
        }

        private void RefreshWallpaper()
        {
            try
            {
                //仍在已断开连接的屏幕上运行的壁纸。
                var allScreens = displayManager.DisplayMonitors.ToList();
                var orphanWallpapers = wallpapers.FindAll(
                    wallpaper => allScreens.Find(
                        screen => wallpaper.Screen.Equals(screen)) == null);

                //如果用户选择的屏幕已断开连接，则将其更新为主屏幕。
                userSettings.Settings.SelectedDisplay =
                    allScreens.Find(x => userSettings.Settings.SelectedDisplay.Equals(x)) ??
                    displayManager.PrimaryDisplayMonitor;
                userSettings.Save<SettingsModel>();

                switch (userSettings.Settings.WallpaperArrangement)
                {
                    case WallpaperArrangement.per:
                        //需要移除未在屏幕上运行的壁纸。
                        if (orphanWallpapers.Count != 0)
                        {
                            var newOrphans = orphanWallpapers.FindAll(
                                oldOrphan => wallpapersDisconnected.Find(
                                    newOrphan => newOrphan.Display.Equals(oldOrphan.Screen)) == null);
                            foreach (var item in newOrphans)
                            {
                                wallpapersDisconnected.Add(new WallpaperLayoutModel(item.Screen, item.Model.LivelyInfoFolderPath));
                            }
                            orphanWallpapers.ForEach(x =>
                            {
                                Logger.Info($"Disconnected Screen: {x.Screen.DeviceName} {x.Screen.Bounds}");
                                x.Dispose();
                            });
                            wallpapers.RemoveAll(x => orphanWallpapers.Contains(x));
                        }
                        break;
                    case WallpaperArrangement.duplicate:
                        if (orphanWallpapers.Count != 0)
                        {
                            orphanWallpapers.ForEach(x =>
                            {
                                Logger.Info($"Disconnected Screen: {x.Screen.DeviceName} {x.Screen.Bounds}");
                                x.Dispose();
                            });
                            wallpapers.RemoveAll(x => orphanWallpapers.Contains(x));
                        }
                        break;
                    case WallpaperArrangement.span:
                        //仅更新壁纸矩形。
                        break;
                }
                //屏幕添加/移除/属性更改时桌面大小发生变化。
                UpdateWallpaperRect();
            }
            catch (Exception ex)
            {
                Logger.Error(ex.ToString());
            }
            finally
            {
                //通知显示器/壁纸变更。
                WallpaperChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private void UpdateWallpaperRect()
        {
            if (displayManager.IsMultiScreen() && userSettings.Settings.WallpaperArrangement == WallpaperArrangement.span)
            {
                if (wallpapers.Count != 0)
                {
                    //Wallpapers[0].Play();
                    var screenArea = displayManager.VirtualScreenBounds;
                    Logger.Info($"Updating wallpaper rect(Span): ({screenArea.Width}, {screenArea.Height}).");
                    //用于播放/暂停，设置新的元数据。
                    Wallpapers[0].Screen = displayManager.PrimaryDisplayMonitor;
                    if (!NativeMethods.SetWindowPos(Wallpapers[0].Handle,
                        1,
                        0,
                        0,
                        screenArea.Width,
                        screenArea.Height,
                        (int)(NativeMethods.SetWindowPosFlags.SWP_NOACTIVATE | NativeMethods.SetWindowPosFlags.SWP_NOZORDER)))
                    {
                        Logger.Info(LogUtil.GetWin32Error("Failed to update wallpaper rect."));
                    }
                }
            }
            else
            {
                int i;
                foreach (var screen in displayManager.DisplayMonitors.ToList())
                {
                    if ((i = wallpapers.FindIndex(x => x.Screen.Equals(screen))) != -1)
                    {
                        //Wallpapers[i].Play();
                        Logger.Info($"Updating wallpaper rect(Screen): {Wallpapers[i].Screen.Bounds} -> {screen.Bounds}.");
                        //用于播放/暂停，设置新的元数据。
                        Wallpapers[i].Screen = screen;

                        var screenArea = displayManager.VirtualScreenBounds;
                        if (!NativeMethods.SetWindowPos(Wallpapers[i].Handle,
                            1,
                            (screen.Bounds.X - screenArea.Location.X),
                            (screen.Bounds.Y - screenArea.Location.Y),
                            (screen.Bounds.Width),
                            (screen.Bounds.Height),
                            (int)(NativeMethods.SetWindowPosFlags.SWP_NOACTIVATE | NativeMethods.SetWindowPosFlags.SWP_NOZORDER)))
                        {
                            Logger.Info(LogUtil.GetWin32Error("Failed to update wallpaper rect."));
                        }
                    }
                }
            }
            RefreshDesktop();
        }

        private void RestoreDisconnectedWallpapers()
        {
            try
            {
                switch (userSettings.Settings.WallpaperArrangement)
                {
                    case WallpaperArrangement.per:
                        //屏幕重新连接时，为先前移除的壁纸查找屏幕..
                        var wallpapersToRestore = wallpapersDisconnected.FindAll(wallpaper => displayManager.DisplayMonitors.FirstOrDefault(
                            screen => wallpaper.Display.Equals(screen)) != null);
                        RestoreWallpaper(wallpapersToRestore);
                        break;
                    case WallpaperArrangement.span:
                        //UpdateWallpaperRect() 应能正常处理。
                        //todo: 如果所有屏幕都断开连接怎么办？
                        break;
                    case WallpaperArrangement.duplicate:
                        if ((displayManager.DisplayMonitors.Count > Wallpapers.Count) && Wallpapers.Count != 0)
                        {
                            var newScreen = displayManager.DisplayMonitors.FirstOrDefault(screen => Wallpapers.FirstOrDefault(
                                wp => wp.Screen.Equals(screen)) == null);
                            if (newScreen != null)
                            {
                                //多个屏幕只需调用一次。
                                _ = SetWallpaperAsync(Wallpapers[0].Model, newScreen);
                            }
                        }
                        //todo: 如果所有屏幕都断开连接怎么办？
                        break;
                }
            }
            catch (Exception e)
            {
                Logger.Error("Failed to restore disconnected wallpaper(s): " + e.ToString());
            }
        }

        private void RestoreWallpaper(List<WallpaperLayoutModel> wallpaperLayout)
        {
            foreach (var layout in wallpaperLayout)
            {
                LibraryModel libraryItem = null;
                try
                {
                    libraryItem = wallpaperLibraryFactory.CreateFromDirectory(layout.LivelyInfoPath);
                }
                catch (Exception e)
                {
                    Logger.Info($"Skipping restoration of {layout.LivelyInfoPath} | {e.Message}");
                    wallpapersDisconnected.Remove(layout);
                }

                var screen = displayManager.DisplayMonitors.FirstOrDefault(x => x.Equals(layout.Display));
                if (screen == null)
                {
                    Logger.Info($"Screen missing, skipping restoration of {layout.LivelyInfoPath} | {layout.Display.DeviceName}");
                    if (!wallpapersDisconnected.Contains(layout))
                    {
                        Logger.Info($"Wallpaper queued to disconnected screenlist {layout.LivelyInfoPath} | {layout.Display.DeviceName}");
                        wallpapersDisconnected.Add(new WallpaperLayoutModel((DisplayMonitor)layout.Display, layout.LivelyInfoPath));
                    }
                }
                else
                {
                    Logger.Info($"Restoring wallpaper {libraryItem.Title} | {libraryItem.LivelyInfoFolderPath}");
                    _ = SetWallpaperAsync(libraryItem, screen);
                    wallpapersDisconnected.Remove(layout);
                }
            }
        }

        /// <summary>
        /// 从保存的数据恢复壁纸。
        /// </summary>
        public void RestoreWallpaper()
        {
            try
            {
                var wallpaperLayout = userSettings.WallpaperLayout;
                if (userSettings.Settings.WallpaperArrangement == WallpaperArrangement.span ||
                    userSettings.Settings.WallpaperArrangement == WallpaperArrangement.duplicate)
                {
                    if (wallpaperLayout.Count != 0)
                    {
                        var libraryItem = wallpaperLibraryFactory.CreateFromDirectory(wallpaperLayout[0].LivelyInfoPath);
                        SetWallpaperAsync(libraryItem, displayManager.PrimaryDisplayMonitor);
                    }
                }
                else if (userSettings.Settings.WallpaperArrangement == WallpaperArrangement.per)
                {
                    RestoreWallpaper(wallpaperLayout);
                }
            }
            catch (Exception e)
            {
                Logger.Error($"Failed to restore wallpaper: {e}");
            }
        }

        public void CloseAllWallpapers()
        {
            CloseAllWallpapers(fireEvent: true);
        }

        private void CloseAllWallpapers(bool fireEvent)
        {
            if (Wallpapers.Count > 0)
            {
                wallpapers.ForEach(x =>
                {
                    x.Close();
                    x.Dispose();
                });
                wallpapers.Clear();
                watchdog.Clear();

                if (fireEvent)
                    WallpaperChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public void CloseWallpaper(DisplayMonitor display)
        {
            CloseWallpaper(display: display, fireEvent: true);
        }

        private void CloseWallpaper(DisplayMonitor display, bool fireEvent)
        {
            var tmp = wallpapers.FindAll(x => x.Screen.Equals(display));
            if (tmp.Count > 0)
            {
                tmp.ForEach(x =>
                {
                    if (x.Pid is int pid)
                        watchdog.Remove(pid);

                    x.Close();
                    x.Dispose();
                });
                wallpapers.RemoveAll(x => tmp.Contains(x));

                if (fireEvent)
                    WallpaperChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public void CloseWallpaper(WallpaperType type)
        {
            var tmp = wallpapers.FindAll(x => x.Category == type);
            if (tmp.Count > 0)
            {
                tmp.ForEach(x =>
                {
                    if (x.Pid is int pid)
                        watchdog.Remove(pid);

                    x.Close();
                    x.Dispose();
                });
                wallpapers.RemoveAll(x => tmp.Contains(x));
                WallpaperChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public void CloseWallpaper(LibraryModel wp)
        {
            CloseWallpaper(wp: wp, fireEvent: true);
        }

        private void CloseWallpaper(LibraryModel wp, bool fireEvent)
        {
            //注意：为了保持与现有代码的兼容性，仍使用 ILibraryModel。
            var tmp = wallpapers.FindAll(x => x.Model.LivelyInfoFolderPath == wp.LivelyInfoFolderPath);
            if (tmp.Count > 0)
            {
                tmp.ForEach(x =>
                {
                    if (x.Pid is int pid)
                        watchdog.Remove(pid);

                    x.Close();
                    x.Dispose();
                });
                wallpapers.RemoveAll(x => tmp.Contains(x));

                if (fireEvent)
                    WallpaperChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public void SendMessageWallpaper(string info_path, IpcMessage msg)
        {
            wallpapers.ForEach(x =>
            {
                if (x.Model.LivelyInfoFolderPath == info_path)
                    x.SendMessage(msg);
            });
        }

        public void SendMessageWallpaper(DisplayMonitor display, string info_path, IpcMessage msg)
        {
            wallpapers.ForEach(x =>
            {
                if (x.Screen.Equals(display) && info_path == x.Model.LivelyInfoFolderPath)
                    x.SendMessage(msg);
            });
        }

        /// <summary>
        /// 强制重绘桌面——清除屏幕上残留的壁纸。
        /// </summary>
        public void RefreshDesktop()
        {
            // 否则会销毁当前的 WorkerW
            if (isRaisedDesktopWithLayeredShellView)
                return;

            NativeMethods.SystemParametersInfo(NativeMethods.SPI_SETDESKWALLPAPER, 0, null, NativeMethods.SPIF_UPDATEINIFILE);
        }

        private bool TryAttachToDesktop(IntPtr hwnd)
        {
            if (IsWindows7)
            {
                if (!WindowUtil.TrySetParent(hwnd, progman))
                    return false;
            }
            else
            {
                if (isRaisedDesktopWithLayeredShellView && !isWorkerWParent)
                {
                    WindowUtil.SetWindowStyle(hwnd, NativeMethods.WindowStyles.WS_CHILD);
                    // 如有需要，添加 WS_EX_LAYERED。
                    // 注意：如果在 SetParent 之后附加，Godot 无法应用 WS_EX_LAYERED。
                    WindowUtil.SetWindowTransparency(hwnd, 255);

                    if (!WindowUtil.TrySetParent(hwnd, progman))
                        return false;

                    var windowFlags = (int)(NativeMethods.SetWindowPosFlags.SWP_NOMOVE
                        | NativeMethods.SetWindowPosFlags.SWP_NOSIZE
                        | NativeMethods.SetWindowPosFlags.SWP_NOACTIVATE);

                    NativeMethods.SetWindowPos(hwnd,
                        (int)shellDLL_DefView,
                        0,
                        0,
                        0,
                        0,
                        windowFlags);
                    EnsureWorkerWZOrder();
                }
                else
                {
                    if (!WindowUtil.TrySetParent(hwnd, workerW))
                        return false;
                }
            }
            return true;
        }

        private void EnsureWorkerWZOrder()
        {
            if (!isRaisedDesktopWithLayeredShellView || isWorkerWParent)
                return;

            if (WindowUtil.GetLastChildWindow(progman) != workerW)
            {
                Logger.Error("Unexpected WorkerW Z-order.");
                var windowFlags = (int)(NativeMethods.SetWindowPosFlags.SWP_NOMOVE
                    | NativeMethods.SetWindowPosFlags.SWP_NOSIZE
                    | NativeMethods.SetWindowPosFlags.SWP_NOACTIVATE);

                NativeMethods.SetWindowPos(workerW,
                    (int)NativeMethods.HWNDInsertAfter.HWND_BOTTOM,
                    0,
                    0,
                    0,
                    0,
                    windowFlags);
            }
        }

        private async void WndProc_TaskbarCreated(object sender, EventArgs e)
        {
            Logger.Info("WM_TASKBARCREATED: New taskbar created.");
            int newExplorerPid = GetTaskbarExplorerPid();
            if (prevExplorerPid != newExplorerPid)
            {
                // 检测资源管理器崩溃，否则 DPI 更改也会发送 WM_TASKBARCREATED。
                Logger.Info($"Explorer crashed, pid mismatch: {prevExplorerPid} != {newExplorerPid}");
                if ((DateTime.Now - prevExplorerCrashTime).TotalSeconds > userSettings.Settings.TaskbarCrashTimeOutDelay)
                {
                    await ResetWallpaperAsync();
                }
                else
                {
                    Logger.Warn("Explorer restarted multiple times in the last 30s.");
                    _ = Task.Run(() => MessageBox.Show(Properties.Resources.DescExplorerCrash,
                            $"{Properties.Resources.TitleAppName} - {Properties.Resources.TextError}",
                            MessageBoxButton.OK, MessageBoxImage.Error));
                    CloseAllWallpapers();
                    await ResetWallpaperAsync();
                }
                prevExplorerCrashTime = DateTime.Now;
                prevExplorerPid = newExplorerPid;
            }

        }

        private async void SystemEvents_SessionSwitch(object sender, SessionSwitchEventArgs e)
        {
            if (e.Reason == SessionSwitchReason.SessionUnlock)
            {
                if (userSettings.Settings.IsRestartAfterLockscreen)
                {
                    Logger.Info("Desktop unlocked, resetting wallpaper service.");
                    await ResetWallpaperAsync();
                }
                else
                {
                    //问题: https://github.com/rocksdanister/lively/issues/802
                    if (!(DesktopWorkerW == IntPtr.Zero || NativeMethods.IsWindow(DesktopWorkerW)))
                    {
                        Logger.Info("WorkerW invalid after unlock, resetting..");
                        await ResetWallpaperAsync();
                    }
                    else
                    {
                        await Task.Delay(1000);
                        if (Wallpapers.Any(x => x.IsExited))
                        {
                            Logger.Info("Wallpaper crashed after unlock, resetting..");
                            await ResetWallpaperAsync();
                        }
                    }
                }
            }
        }

        private void RawInput_MouseMoveRaw(object sender, MouseRawArgs e)
        {
            // 除非已配置，否则不在桌面时不转发。
            if (userSettings.Settings.InputForward == InputForwardMode.off || !IsDesktop() && !userSettings.Settings.MouseInputMovAlways)
                return;

            try
            {
                ForwardMouseToWallpapers(e.X, e.Y, InputUtil.MouseMove);
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
            }
        }

        private void RawInput_MouseDownRaw(object sender, MouseClickRawArgs e)
        {
            if (userSettings.Settings.InputForward == InputForwardMode.off || !IsDesktop())
                return;

            try
            {
                switch (e.Button)
                {
                    case RawInputMouseBtn.left:
                        if (!InputUtil.IsMouseButtonsSwapped)
                            ForwardMouseToWallpapers(e.X, e.Y, InputUtil.MouseLeftButtonDown);
                        break;
                    case RawInputMouseBtn.right:
                        if (InputUtil.IsMouseButtonsSwapped)
                            ForwardMouseToWallpapers(e.X, e.Y, InputUtil.MouseLeftButtonDown);
                        break;
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
            }
        }

        private void RawInput_MouseUpRaw(object sender, MouseClickRawArgs e)
        {
            if (userSettings.Settings.InputForward == InputForwardMode.off || !IsDesktop())
                return;

            try
            {
                switch (e.Button)
                {
                    case RawInputMouseBtn.left:
                        if (!InputUtil.IsMouseButtonsSwapped)
                            ForwardMouseToWallpapers(e.X, e.Y, InputUtil.MouseLeftButtonUp);
                        break;
                    case RawInputMouseBtn.right:
                        if (InputUtil.IsMouseButtonsSwapped)
                            ForwardMouseToWallpapers(e.X, e.Y, InputUtil.MouseLeftButtonUp);
                        break;
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
            }
        }

        private void RawInput_KeyboardClickRaw(object sender, KeyboardClickRawArgs e)
        {
            try
            {
                // 不在桌面时不转发。
                if (userSettings.Settings.InputForward != InputForwardMode.mousekeyboard || !IsDesktop())
                    return;

                // 根据光标检测活动壁纸。
                if (!NativeMethods.GetCursorPos(out NativeMethods.POINT P))
                    return;

                var display = displayManager.GetDisplayMonitorFromPoint(new System.Drawing.Point(P.X, P.Y));
                foreach (var wallpaper in Wallpapers)
                {
                    if (wallpaper.Category.IsDeviceInputAllowed() &&
                        (display.Equals(wallpaper.Screen) || userSettings.Settings.WallpaperArrangement == WallpaperArrangement.span))
                    {
                        InputUtil.ForwardMessageKeyboard(wallpaper.InputHandle, e.WindowMessage, e.VirtualKey, e.ScanCode, e.IsKeyDown);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
            }
        }

        private void ForwardMouseToWallpapers(int x, int y, Action<IntPtr, int, int> forwardAction)
        {
            var display = displayManager.GetDisplayMonitorFromPoint(new System.Drawing.Point(x, y));
            var pos = userSettings.Settings.WallpaperArrangement switch
            {
                WallpaperArrangement.per => InputUtil.ToMouseDisplayLocal(x, y, display.Bounds),
                WallpaperArrangement.span => InputUtil.ToMouseSpanLocal(x, y, displayManager.VirtualScreenBounds),
                WallpaperArrangement.duplicate => InputUtil.ToMouseDisplayLocal(x, y, display.Bounds),
                _ => InputUtil.ToMouseDisplayLocal(x, y, display.Bounds),
            };

            foreach (var wallpaper in Wallpapers)
            {
                if (wallpaper.Category.IsDeviceInputAllowed() &&
                    (wallpaper.Screen.Equals(display) || userSettings.Settings.WallpaperArrangement == WallpaperArrangement.span))
                {
                    forwardAction(wallpaper.InputHandle, pos.X, pos.Y);
                }
            }
        }

        private void Playback_WallpaperControlChanged(object sender, WallpaperControlEventArgs e)
        {
            try
            {
                foreach (var wallpaper in Wallpapers)
                {
                    // 如果目标是特定显示器而当前不是，则跳过
                    if (e.Display != null && !wallpaper.Screen.Equals(e.Display))
                        continue;

                    switch (e.Action)
                    {
                        case WallpaperControlAction.Pause:
                            wallpaper.Pause();
                            break;
                        case WallpaperControlAction.Play:
                            wallpaper.Play();
                            break;
                        case WallpaperControlAction.SetVolume:
                            wallpaper.SetVolume(e.Volume ?? 0);
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
            }
        }

        public void StartScreensaverIdleTimer(uint idleTime)
        {
            if (idleTime == 0)
            {
                StopScreensaverIdleTimer();
            }
            else
            {
                Logger.Info("Starting screensaver idle wait {0}ms..", idleTime);
                screensaverIdleWaitTime = idleTime;
                screensaverIdleTimer.Start();
            }
        }

        public void StopScreensaverIdleTimer()
        {
            if (screensaverIdleTimer.Enabled)
            {
                Logger.Info("Stopping screensaver idle wait..");
                screensaverIdleTimer.Stop();
            }
        }

        private async void ScreensaverIdleTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            try
            {
                // 仅在输入空闲、非独占全屏窗口且 SMTC 媒体未播放时启动。
                if (SystemIdleUtil.GetLastInputTime() >= screensaverIdleWaitTime
                    && !SystemIdleUtil.IsExclusiveFullScreenAppRunning()
                    && !await SystemIdleUtil.IsSmtcPlayingAsync())
                {
                    // 检查不支持 SMTC 的应用程序（游戏和较旧的媒体播放器）的活动音频会话
                    if (!userSettings.Settings.ScreensaverAudioIdleCheck ||
                        SystemIdleUtil.GetActiveAudioSessionPids().All(p => Wallpapers.Any(w => w.Pid != null && w.Pid == p)))
                    {
                        // 所有音频都来自壁纸。
                        await screensaver.StartAsync(userSettings.Settings.ScreensaverFadeIn);
                    }
                    else
                    {
                        // 音频会话静音，跳过屏幕保护程序。
                    }
                }
            }
            catch (Exception ex) {
                Logger.Error(ex);
            }
        }

        private bool IsDesktop()
        {
            IntPtr hWnd = NativeMethods.GetForegroundWindow();
            return (IntPtr.Equals(hWnd, original_WorkerW) || IntPtr.Equals(hWnd, progman));
        }

        private static int GetTaskbarExplorerPid()
        {
            _ = NativeMethods.GetWindowThreadProcessId(NativeMethods.FindWindow("Shell_TrayWnd", null), out int pid);
            return pid;
        }

        private static bool IsWindows7 => 
            Environment.OSVersion.Version.Major == 6 && Environment.OSVersion.Version.Minor == 1;

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    WallpaperChanged -= SetupDesktop_WallpaperChanged;
                    workerWHook?.Dispose();
                    screensaverIdleTimer?.Dispose();
                    CloseAllWallpapers(false);
                    RefreshDesktop();

                    //不需要..（如果使用需要重启。）
                    //NativeMethods.SendMessage(workerw, (int)NativeMethods.WM.CLOSE, IntPtr.Zero, IntPtr.Zero);
                }

                // TODO: 释放非托管资源（非托管对象）并重写终结器
                // TODO: 将大型字段设置为 null
                disposedValue = true;
            }
        }

        // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
        // ~WinDesktopCore()
        // {
        //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        //     Dispose(disposing: false);
        // }

        public void Dispose()
        {
            // 不要更改此代码。请将清理代码放入 'Dispose(bool disposing)' 方法中
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
