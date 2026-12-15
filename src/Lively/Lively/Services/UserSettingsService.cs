using Lively.Common;
using Lively.Common.Helpers.Storage;
using Lively.Common.Services;
using Lively.Core.Display;
using Lively.Models;
using Lively.Models.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Lively.Services
{
    public class UserSettingsService : IUserSettingsService
    {
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();

        private readonly IDisplayManager displayManager;
        private readonly string settingsPath = Constants.CommonPaths.UserSettingsPath;
        private readonly string appRulesPath = Constants.CommonPaths.AppRulesPath;
        private readonly string wallpaperLayoutPath = Constants.CommonPaths.WallpaperLayoutPath;

        public UserSettingsService(IDisplayManager displayManager)
        {
            this.displayManager = displayManager;

            Load<SettingsModel>();
            Load<List<ApplicationRulesModel>>();
            Load<List<WallpaperLayoutModel>>();

            // 播放器插件被更改/缺失时的回退处理。
            Settings.VideoPlayer = GetAvailableVideoPlayerOrDefault(Settings.VideoPlayer);
            Settings.GifPlayer = GetAvailableGifPlayerOrDefault(Settings.GifPlayer);
            Settings.WebBrowser = GetAvailableWebPlayerOrDefault(Settings.WebBrowser);
            Settings.PicturePlayer = GetAvailablePicturePlayerOrDefault(Settings.PicturePlayer);
            // 显示器断开连接或未设置时的回退处理。
            Settings.SelectedAudioOutputDisplay = ResolveDisplay(Settings.SelectedAudioOutputDisplay);
            Settings.SelectedDisplay = ResolveDisplay(Settings.SelectedDisplay);

            // 先前安装的版本与当前实例不同。  
            if (!Settings.AppVersion.Equals(Assembly.GetExecutingAssembly().GetName().Version.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                Settings.AppPreviousVersion = Settings.AppVersion;
                Settings.AppVersion = Assembly.GetExecutingAssembly().GetName().Version.ToString();
                Settings.IsUpdated = true;
                // 通知用户后，UI 程序关闭时将此标志设为 false。
                Settings.IsUpdatedNotify = true;
                // 保存新的 AppVersion。
                Save<SettingsModel>();
            }
            else if (Settings.IsUpdated)
            {
                // 每次更新后 IsUpdated 仅设置一次。
                Settings.IsUpdated = false;
                Save<SettingsModel>();
            }

            // 拒绝不支持的语言。
            Settings.Language = Languages.SupportedLanguages.FirstOrDefault(x => x.Code == Settings.Language)?.Code ?? string.Empty;
        }

        public SettingsModel Settings { get; private set; }
        public List<ApplicationRulesModel> AppRules { get; private set; }
        public List<WallpaperLayoutModel> WallpaperLayout { get; private set; }

        public void Save<T>()
        {
            if (typeof(T) == typeof(SettingsModel))
            {
                JsonStorage<SettingsModel>.StoreData(settingsPath, Settings);
            }
            else if (typeof(T) == typeof(List<ApplicationRulesModel>))
            {
                JsonStorage<List<ApplicationRulesModel>>.StoreData(appRulesPath, AppRules);
            }
            else if (typeof(T) == typeof(List<WallpaperLayoutModel>))
            {
                JsonStorage<List<WallpaperLayoutModel>>.StoreData(wallpaperLayoutPath, WallpaperLayout);
            }
            else
            {
                throw new InvalidCastException($"Type not found: {typeof(T)}");
            }
        }

        public void Load<T>()
        {
            if (typeof(T) == typeof(SettingsModel))
            {
                Settings = LoadOrInitialize(settingsPath, () => {
                    Settings = new SettingsModel();
                    Save<SettingsModel>();
                    return Settings;
                });
            }
            else if (typeof(T) == typeof(List<ApplicationRulesModel>))
            {
                AppRules = LoadOrInitialize(appRulesPath, () => {
                    AppRules = [];
                    Save<List<ApplicationRulesModel>>();
                    return AppRules;
                });
            }
            else if (typeof(T) == typeof(List<WallpaperLayoutModel>))
            {
                WallpaperLayout = LoadOrInitialize(wallpaperLayoutPath, () => {
                    WallpaperLayout = [];
                    Save<List<WallpaperLayoutModel>>();
                    return WallpaperLayout;
                });
            }
            else
            {
                throw new InvalidCastException($"Type not found: {typeof(T)}");
            }
        }

        private static T LoadOrInitialize<T>(string path, Func<T> defaultAction)
        {
            if (File.Exists(path))
            {
                try
                {
                    return JsonStorage<T>.LoadData(path);
                }
                catch (Exception ex)
                {
                    Logger.Error(ex);
                }
            }
            else
            {
                Logger.Info($"File not found for {typeof(T).FullName}, creating default at {path}");
            }

            return defaultAction();
        }

        private static LivelyMediaPlayer GetAvailableVideoPlayerOrDefault(LivelyMediaPlayer mp)
        {
            var isAvailable  = mp switch
            {
                LivelyMediaPlayer.libvlc => false, //已弃用
                LivelyMediaPlayer.libmpv => false, //已弃用
                LivelyMediaPlayer.wmf => File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Constants.PlayerPartialPaths.WmfPath)),
                LivelyMediaPlayer.libvlcExt => File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Constants.PlayerPartialPaths.LibVlcPath)),
                LivelyMediaPlayer.libmpvExt => false, //已弃用
                LivelyMediaPlayer.mpv => File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Constants.PlayerPartialPaths.MpvPath)),
                LivelyMediaPlayer.vlc => File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Constants.PlayerPartialPaths.VlcPath)),
                _ => false,
            };
            // 假定默认项始终可用。
            return isAvailable ? mp : Constants.AppDefaults.VideoPlayer;
        }

        private static LivelyGifPlayer GetAvailableGifPlayerOrDefault(LivelyGifPlayer gp)
        {
            var isAvailable = gp switch
            {
                LivelyGifPlayer.win10Img => false, //xaml island
                LivelyGifPlayer.libmpvExt => false, //已弃用
                LivelyGifPlayer.mpv => File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Constants.PlayerPartialPaths.MpvPath)),
                LivelyGifPlayer.libvlcExt => File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Constants.PlayerPartialPaths.LibVlcPath)),
                _ => false,
            };
            return isAvailable ? gp : Constants.AppDefaults.GifPlayer;
        }

        private static LivelyPicturePlayer GetAvailablePicturePlayerOrDefault(LivelyPicturePlayer pp)
        {
            var isAvailable = pp switch
            {
                LivelyPicturePlayer.picture => false,
                LivelyPicturePlayer.winApi => false,
                LivelyPicturePlayer.mpv => File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Constants.PlayerPartialPaths.MpvPath)),
                LivelyPicturePlayer.wmf => false,
                _ => false,
            };
            return isAvailable ? pp : Constants.AppDefaults.PicturePlayer;
        }

        private static LivelyWebBrowser GetAvailableWebPlayerOrDefault(LivelyWebBrowser wp)
        {
            var isAvailable = wp switch
            {
                LivelyWebBrowser.cef => File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Constants.PlayerPartialPaths.CefSharpPath)),
                LivelyWebBrowser.webview2 => File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Constants.PlayerPartialPaths.WebView2Path)),
                _ => false,
            };
            return isAvailable ? wp : Constants.AppDefaults.WebBrowser;
        }

        private DisplayMonitor ResolveDisplay(DisplayMonitor current)
        {
            return current != null
                ? displayManager.DisplayMonitors.FirstOrDefault(x => x.Equals(current)) ?? displayManager.PrimaryDisplayMonitor
                : displayManager.PrimaryDisplayMonitor;
        }
    }
}
