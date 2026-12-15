using Lively.Models.Enums;
using System;
using System.IO;

namespace Lively.Models
{
    public class SettingsModel
    {
        public string AppVersion { get; set; }
        public string AppPreviousVersion { get; set; }
        public string Language { get; set; }
        public bool Startup { get; set; }
        /// <summary>
        /// 将用户打开的壁纸添加到库中。
        /// </summary>
        public bool GenerateTile { get; set; }
        public bool LivelyZipGenerate { get; set; }
        /// <summary>
        /// 在库中壁纸卡片的右上角显示壁纸信息图标。
        /// </summary>
        public bool WaterMarkTile { get; set; }
        public bool IsFirstRun { get; set; }
        public bool ControlPanelOpened { get; set; }
        public AppRules AppFocusPause { get; set; }

        public AppRules AppFullscreenPause { get; set; }
        public AppRules BatteryPause { get; set; }
        public AppRules RemoteDesktopPause { get; set; }
        public AppRules PowerSaveModePause { get; set; }
        public DisplayPause DisplayPauseSettings { get; set; }
        public ProcessMonitorAlgorithm ProcessMonitorAlgorithm { get; set; }
        /// <summary>
        /// 显示动态的库卡片。
        /// </summary>
        public bool LiveTile { get; set; }
        public WallpaperScaler ScalerVideo { get; set; }
        public WallpaperScaler ScalerGif { get; set; }
        public WallpaperArrangement WallpaperArrangement { get; set; }
        public string SavedURL { get; set; }
        public string IgnoreUpdateTag { get; set; }
        /// <summary>
        /// 计时器间隔（毫秒），用于监控运行中的应用以决定壁纸的暂停/播放。
        /// </summary>
        public int ProcessTimerInterval { get; set; }
        /// <summary>
        /// 应用程序壁纸启动超时（毫秒），如果 GUI 未在此时间范围内就绪，lively 将终止壁纸。
        /// </summary>
        public int WallpaperWaitTime { get; set; }
        public bool SafeShutdown { get; set; }
        public bool IsRestart { get; set; }
        public InputForwardMode InputForward { get; set; }
        /// <summary>
        /// True：始终转发鼠标移动，即使前台应用已打开；
        /// False：仅在桌面上转发。
        /// </summary>
        public bool MouseInputMovAlways { get; set; }
        public int TileSize { get; set; }
        public DisplayIdentificationMode DisplayIdentification { get; set; }
        public LivelyMediaPlayer VideoPlayer { get; set; }
        /// <summary>
        /// 视频 GPU 解码
        /// </summary>
        public bool VideoPlayerHwAccel { get; set; }
        /// <summary>
        /// Gif 和图片壁纸播放器。
        /// </summary>
        public LivelyGifPlayer GifPlayer { get; set; }
        public LivelyPicturePlayer PicturePlayer { get; set; }
        public LivelyWebBrowser WebBrowser { get; set; }
        public bool GifCapture { get; set; }
        public bool MultiFileAutoImport { get; set; }
        public DisplayMonitor SelectedDisplay { get; set; }
        public LivelyGUIState UIMode { get; set; }
        public string WallpaperDir { get; set; }
        public bool WallpaperDirMoveExistingWallpaperNewDir { get; set; }
        public bool SysTrayIcon { get; set; }
        public bool AutoDetectOnlineStreams { get; set; }
        public bool IsVideoPlayerForStreams { get; set; }
        public bool ExtractStreamMetaData { get; set; }
        /// <summary>
        /// Cefsharp 调试端口。
        /// </summary>
        public string WebDebugPort { get; set; }
        public int WallpaperBundleVersion { get; set; }
        public StreamQualitySuggestion StreamQuality { get; set; }
        /// <summary>
        /// 0 - 100 音量级别，影响所有壁纸类型。
        /// </summary>
        public int AudioVolumeGlobal { get; set; }
        public bool AudioOnlyOnDesktop { get; set; }
        public WallpaperScaler WallpaperScaling { get; set; }
        public bool CefDiskCache { get; set; }
        public bool DebugMenu { get; set; }
        /// <summary>
        /// 从 lively-beta 仓库获取 lively 测试版发布更新。
        /// </summary>
        public bool IsBetaOptIn { get; set; }
        /// <summary>
        /// 当前未使用。
        /// </summary>
        public AppTheme ApplicationTheme { get; set; }
        /// <summary>
        /// 将壁纸的屏幕截图设置为锁屏图片。
        /// </summary>
        public bool LockScreenAutoWallpaper { get; set; }
        /// <summary>
        /// 将壁纸的屏幕截图设置为桌面图片。
        /// </summary>
        public bool DesktopAutoWallpaper { get; set; }
        public TaskbarTheme SystemTaskbarTheme { get; set; }
        public ScreensaverType ScreensaverType { get; set; }
        public WallpaperArrangement ScreensaverArragement { get; set; }
        public ScreensaverIdleTime ScreensaverIdleDelay { get; set; }
        public bool ScreensaverOledWarning { get; set; }
        public bool ScreensaverEmptyScreenShowBlack { get; set; }
        public bool ScreensaverLockOnResume { get; set; }
        public int ScreensaverGlobalVolume { get; set; }
        public bool ScreensaverFadeIn { get; set; }
        public int ScreensaverGracePeriod { get; set; }
        public int ScreensaverLockWaitTimeout { get; set; }
        public bool ScreensaverAudioIdleCheck { get; set; }
        public bool KeepAwakeUI { get; set; }
        public bool RememberSelectedScreen { get; set; }
        public bool IsUpdated { get; set; }
        public bool IsUpdatedNotify { get; set; }
        public string VisualizerAudioDeviceId { get; set; }
        /// <summary>
        /// 如果插件缺失则通知用户。
        /// </summary>
        public bool IsScreensaverPluginNotify { get; set; }
        public string ApplicationThemeBackgroundPath { get; set; }
        public AppThemeBackground ApplicationThemeBackground { get; set; }
        public int ThemeBundleVersion { get; set; }
        /// <summary>
        /// 任务栏重启（暗示系统不稳定）之间用于停止 Lively 的时间（秒）。
        /// </summary>
        public int TaskbarCrashTimeOutDelay { get; set; }
        public double ProcessMonitorGridTileCoverageThreshold { get; set; }
        public int ProcessMonitorGridTileSize { get; set; }
        public TargetColorspaceHintMode VideoTargetColorSpaceMode { get; set; }
        public DisplayAudioMode DisplayAudioOutput { get; set; }
        public DisplayMonitor SelectedAudioOutputDisplay { get; set; }
        public bool IsRestartAfterLockscreen { get; set; }
        public bool IsWorkerWParent { get; set; }

        public SettingsModel()
        {
            SavedURL = "https://livelywallpaper.net/demo";
            ProcessMonitorAlgorithm = ProcessMonitorAlgorithm.grid;
            WallpaperArrangement = WallpaperArrangement.per;
            ScreensaverArragement = WallpaperArrangement.per;
            ScreensaverType = ScreensaverType.wallpaper;
            ScreensaverGracePeriod = 5;
            ScreensaverLockWaitTimeout = 5;
            ScreensaverAudioIdleCheck = true;
            AppVersion = System.Reflection.Assembly.GetEntryAssembly().GetName().Version.ToString();
            AppPreviousVersion = string.Empty;
            Startup = true;
            IsFirstRun = true;
            ControlPanelOpened = false;
            AppFocusPause = AppRules.ignore;
            AppFullscreenPause = AppRules.pause;
            BatteryPause = AppRules.ignore;
            VideoPlayer = LivelyMediaPlayer.mpv;
            VideoPlayerHwAccel = true;
            WebBrowser = LivelyWebBrowser.webview2;
            GifPlayer = LivelyGifPlayer.mpv;
            PicturePlayer = LivelyPicturePlayer.mpv;
            ProcessMonitorGridTileCoverageThreshold = 0.05;
            ProcessMonitorGridTileSize = 50;

            WallpaperWaitTime = 20000; // 20 秒
            ProcessTimerInterval = 500; //可减小到 250 以获得更快响应。
            StreamQuality = StreamQualitySuggestion.High;
            GenerateTile = true;
            LivelyZipGenerate = false;
            WaterMarkTile = true;
            IgnoreUpdateTag = null;

            //媒体缩放
            ScalerVideo = WallpaperScaler.fill;
            ScalerGif = WallpaperScaler.fill;
            GifCapture = true;
            MultiFileAutoImport = true;

            SafeShutdown = true;
            IsRestart = false;

            InputForward = InputForwardMode.mouse;
            MouseInputMovAlways = true;

            TileSize = 1;
            DisplayIdentification = DisplayIdentificationMode.deviceId;
            UIMode = LivelyGUIState.normal;
            WallpaperDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Lively Wallpaper", "Library");
            WallpaperDirMoveExistingWallpaperNewDir = true;
            SysTrayIcon = true;
            WebDebugPort = string.Empty;
            AutoDetectOnlineStreams = true;
            IsVideoPlayerForStreams = false;
            ExtractStreamMetaData = true;
            WallpaperBundleVersion = -1;
            ThemeBundleVersion = -1;
            AudioVolumeGlobal = 75;
            AudioOnlyOnDesktop = true;
            WallpaperScaling = WallpaperScaler.fill;
            CefDiskCache = false;
            DebugMenu = false;
            IsBetaOptIn = false;
            ApplicationTheme = AppTheme.Dark;
            RemoteDesktopPause = AppRules.pause;
            PowerSaveModePause = AppRules.ignore;
            LockScreenAutoWallpaper = false;
            DesktopAutoWallpaper = false;
            SystemTaskbarTheme = TaskbarTheme.none;
            ScreensaverIdleDelay = ScreensaverIdleTime.none;
            ScreensaverOledWarning = false;
            ScreensaverEmptyScreenShowBlack = true;
            ScreensaverLockOnResume = false;
            ScreensaverGlobalVolume = 0;
            ScreensaverFadeIn = false;
            KeepAwakeUI = false;
            RememberSelectedScreen = true;
            IsUpdated = false;
            IsUpdatedNotify = false;
            IsScreensaverPluginNotify = true;
            ApplicationThemeBackgroundPath = null;
            ApplicationThemeBackground = AppThemeBackground.default_mica;
            TaskbarCrashTimeOutDelay = 30;
            Language = string.Empty;
            VideoTargetColorSpaceMode = TargetColorspaceHintMode.target;
            VisualizerAudioDeviceId = string.Empty;
            DisplayAudioOutput = DisplayAudioMode.all;
            IsRestartAfterLockscreen = false;
            IsWorkerWParent = false;
        }
    }
}
