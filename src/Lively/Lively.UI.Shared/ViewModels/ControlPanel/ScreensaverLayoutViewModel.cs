using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lively.Common;
using Lively.Common.Factories;
using Lively.Common.Helpers;
using Lively.Common.Helpers.Storage;
using Lively.Common.Services;
using Lively.Grpc.Client;
using Lively.Models;
using Lively.Models.Enums;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Lively.UI.Shared.ViewModels
{
    public partial class ScreensaverLayoutViewModel : ObservableObject
    {
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();
        private readonly IUserSettingsClient userSettings;
        private readonly IDesktopCoreClient desktopCore;
        private readonly IDisplayManagerClient displayManager;
        private readonly IDispatcherService dispatcher;
        private readonly IWallpaperLibraryFactory wallpaperLibraryFactory;
        private readonly LibraryViewModel libraryVm;

        private readonly List<ScreenSaverLayoutModel> screenSaverLayout;

        public ScreensaverLayoutViewModel(IUserSettingsClient userSettings,
            IDesktopCoreClient desktopCore,
            IDisplayManagerClient displayManager,
            IWallpaperLibraryFactory wallpaperLibraryFactory,
            IDispatcherService dispatcher,
            LibraryViewModel libraryVm)
        {
            this.wallpaperLibraryFactory = wallpaperLibraryFactory;
            this.displayManager = displayManager;
            this.userSettings = userSettings;
            this.desktopCore = desktopCore;
            this.libraryVm = libraryVm;
            this.dispatcher = dispatcher;

            SelectedScreensaverArrangementIndex = (int)userSettings.Settings.ScreensaverArragement;
            SelectedScreensaverTypeIndex = (int)userSettings.Settings.ScreensaverType;
            SelectedDisplay = userSettings.Settings.SelectedDisplay;
            screenSaverLayout = GetScreensaverConfigFile();

            // 遵守 10.1.5 软件分发规范
            // 参考：https://learn.microsoft.com/en-us/windows/apps/publish/store-policies
            // 最新版本已内置屏幕保护程序空闲检查，因此不提示用户。
            IsScreensaverPluginNotify = false;
            //IsScreensaverPluginNotify = !PackageUtil.IsRunningAsPackaged &&
            //    !ScreensaverUtil.IsScreensaverSelected("Lively") &&
            //    userSettings.Settings.IsScreensaverPluginNotify;

            UpdateLayout();
            // 当显示器配置更改时也会触发此事件。
            desktopCore.WallpaperChanged += DesktopCore_WallpaperChanged;
        }

        [ObservableProperty]
        private bool isHideDialog;

        [ObservableProperty]
        private bool isShowSettings;

        [RelayCommand]
        private void OpenSettings()
        {
            IsShowSettings = true;
        }

        /// <summary>
        /// 我们仅在瞬态类的运行期间临时保存该选择。
        /// </summary>
        [ObservableProperty]
        private DisplayMonitor selectedDisplay;

        [ObservableProperty]
        private ObservableCollection<ScreenLayoutModel> screenItems = [];

        private ScreenLayoutModel _selectedItem;
        public ScreenLayoutModel SelectedItem
        {
            get => _selectedItem;
            set
            {
                if (value is null)
                    return;

                SetProperty(ref _selectedItem, value);
                RemoveScreensaverCommand.NotifyCanExecuteChanged();

                if (!SelectedDisplay.Equals(value.Screen))
                    SelectedDisplay = value.Screen;
            }
        }

        [ObservableProperty]
        private WallpaperArrangement selectedScreensaverArrangement;

        private int _selectedScreensaverArrangementIndex;
        public int SelectedScreensaverArrangementIndex
        {
            get => _selectedScreensaverArrangementIndex;
            set
            {
                if (userSettings.Settings.ScreensaverArragement != (WallpaperArrangement)value && value != -1)
                {
                    userSettings.Settings.ScreensaverArragement = (WallpaperArrangement)value;
                    UpdateSettingsConfigFile();

                    RemoveScreensaverCommand.NotifyCanExecuteChanged();
                    UpdateLayout();
                }
                SetProperty(ref _selectedScreensaverArrangementIndex, value);
                SelectedScreensaverArrangement = userSettings.Settings.ScreensaverType != ScreensaverType.wallpaper ?
                    (WallpaperArrangement)value : userSettings.Settings.WallpaperArrangement;
            }
        }

        private int _selectedScreensaverTypeIndex;
        public int SelectedScreensaverTypeIndex
        {
            get => _selectedScreensaverTypeIndex;
            set
            {
                if (userSettings.Settings.ScreensaverType != (ScreensaverType)value && value != -1)
                {
                    userSettings.Settings.ScreensaverType = (ScreensaverType)value;
                    UpdateSettingsConfigFile();

                    SelectedScreensaverArrangement = userSettings.Settings.ScreensaverType != ScreensaverType.wallpaper ?
                        userSettings.Settings.ScreensaverArragement : userSettings.Settings.WallpaperArrangement;

                    RemoveScreensaverCommand.NotifyCanExecuteChanged();
                    UpdateLayout();
                }
                SetProperty(ref _selectedScreensaverTypeIndex, value);
                IsScreensaverLayout = (ScreensaverType)value != ScreensaverType.wallpaper;
            }
        }

        [RelayCommand(CanExecute = nameof(IsScreensaverLayout))]
        private async Task AddScreensaver()
        {
            try
            {
                IsHideDialog = true;
                var model = await libraryVm.SelectItem();
                if (model is null)
                    return;

                var layout = userSettings.Settings.ScreensaverArragement switch
                {
                    WallpaperArrangement.per => screenSaverLayout.Find(x => x.Layout == WallpaperArrangement.per)?.Wallpapers?.Find(x => x.Display.Equals(SelectedItem.Screen)),
                    WallpaperArrangement.span => screenSaverLayout.Find(x => x.Layout == WallpaperArrangement.span)?.Wallpapers.FirstOrDefault(),
                    WallpaperArrangement.duplicate => screenSaverLayout.Find(x => x.Layout == WallpaperArrangement.duplicate)?.Wallpapers.FirstOrDefault(),
                    _ => throw new NotImplementedException(),
                };
                // 如果已存在，则仅更改路径并更新布局。
                if (layout is not null)
                    layout.LivelyInfoPath = model.LivelyInfoFolderPath;
                else
                {
                    // 创建新条目。
                    switch (userSettings.Settings.ScreensaverArragement)
                    {
                        case WallpaperArrangement.per:
                            {
                                // 对于此排列方式，我们检查 ScreenlayoutModel 是否已存在，如果存在则直接添加到壁纸数组中。
                                var perLayout = screenSaverLayout.Find(x => x.Layout == WallpaperArrangement.per);
                                if (perLayout is null)
                                {
                                    screenSaverLayout.Add(new ScreenSaverLayoutModel()
                                    {
                                        Layout = userSettings.Settings.ScreensaverArragement,
                                        Wallpapers =
                                        [
                                            new(SelectedItem.Screen, model.LivelyInfoFolderPath)
                                        ]
                                    });
                                }
                                else
                                {
                                    perLayout.Wallpapers.Add(new(SelectedItem.Screen, model.LivelyInfoFolderPath));
                                }
                            }
                            break;
                        case WallpaperArrangement.span:
                        case WallpaperArrangement.duplicate:
                            {
                                screenSaverLayout.Add(new ScreenSaverLayoutModel()
                                {
                                    Layout = userSettings.Settings.ScreensaverArragement,
                                    Wallpapers =
                                    [
                                        new(displayManager.PrimaryMonitor, model.LivelyInfoFolderPath)
                                    ]
                                });
                            }
                            break;
                        default:
                            throw new NotImplementedException();
                    }
                }
            }
            finally
            {
                IsHideDialog = false;
            }
            UpdateScreensaverConfigFile();
            RemoveScreensaverCommand.NotifyCanExecuteChanged();
            UpdateLayout();
        }

        [RelayCommand(CanExecute = nameof(CanRemoveScreensaver))]
        private void RemoveScreensaver()
        {
            switch (userSettings.Settings.ScreensaverArragement)
            {
                case WallpaperArrangement.per:
                    {
                        screenSaverLayout.Find(x => x.Layout == WallpaperArrangement.per)?.Wallpapers?.RemoveAll(x => x.Display.Equals(SelectedItem.Screen));
                        var item = ScreenItems.FirstOrDefault(x => x.Screen.Equals(SelectedItem.Screen));
                        if (item is not null)
                            item.ScreenImagePath = null;
                    }
                    break;
                case WallpaperArrangement.span:
                    {
                        screenSaverLayout.RemoveAll(x => x.Layout == WallpaperArrangement.span);
                        foreach (var item in ScreenItems)
                            item.ScreenImagePath = null;
                    }
                    break;
                case WallpaperArrangement.duplicate:
                    {
                        screenSaverLayout.RemoveAll(x => x.Layout == WallpaperArrangement.duplicate);
                        foreach (var item in ScreenItems)
                            item.ScreenImagePath = null;
                    }
                    break;
                default:
                    throw new NotImplementedException();
            }
            UpdateScreensaverConfigFile();
            RemoveScreensaverCommand.NotifyCanExecuteChanged();
        }

        private bool CanRemoveScreensaver()
        {
            if (userSettings.Settings.ScreensaverType != ScreensaverType.different)
                return false;

            return userSettings.Settings.ScreensaverArragement switch
            {
                WallpaperArrangement.per => screenSaverLayout.Exists(x => x.Layout == WallpaperArrangement.per && x.Wallpapers != null &&  x.Wallpapers.Exists(x => x.Display.Equals(SelectedItem.Screen))),
                WallpaperArrangement.span => screenSaverLayout.Exists(x => x.Layout == WallpaperArrangement.span),
                WallpaperArrangement.duplicate => screenSaverLayout.Exists(x => x.Layout == WallpaperArrangement.duplicate),
                _ => throw new NotImplementedException(),
            };
        }

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(AddScreensaverCommand))]
        private bool isScreensaverLayout;

        [ObservableProperty]
        private bool isScreensaverPluginNotify;

        [RelayCommand]
        private void CloseScreensaverPluginNotify()
        {
            IsScreensaverPluginNotify = false;
            userSettings.Settings.IsScreensaverPluginNotify = false;
            UpdateSettingsConfigFile();
        }

        public void OnWindowClosing()
        {
            desktopCore.WallpaperChanged -= DesktopCore_WallpaperChanged;
        }

        private void DesktopCore_WallpaperChanged(object sender, EventArgs e)
        {
            dispatcher.TryEnqueue(UpdateLayout);
        }

        private void UpdateLayout()
        {
            ScreenItems.Clear();
            switch (userSettings.Settings.ScreensaverType)
            {
                case ScreensaverType.wallpaper:
                    {
                        foreach (var item in displayManager.DisplayMonitors)
                        {
                            // 与根据壁纸排列方式运行的壁纸相同。
                            var wallpaper = userSettings.Settings.WallpaperArrangement switch
                            {
                                WallpaperArrangement.per => desktopCore.Wallpapers.FirstOrDefault(x => item.Equals(x.Display)),
                                WallpaperArrangement.span => desktopCore.Wallpapers.FirstOrDefault(),
                                WallpaperArrangement.duplicate => desktopCore.Wallpapers.FirstOrDefault(),
                                _ => throw new NotImplementedException(),
                            };
                            ScreenItems.Add(new ScreenLayoutModel(item,
                                string.IsNullOrEmpty(wallpaper?.PreviewPath) ? wallpaper?.ThumbnailPath : wallpaper.PreviewPath,
                                null,
                            string.Empty));
                        }
                    }
                    break;
                case ScreensaverType.different:
                    {                       
                        foreach (var item in displayManager.DisplayMonitors)
                        {
                            var screensaver = screenSaverLayout is null ? null : userSettings.Settings.ScreensaverArragement switch
                            {
                                WallpaperArrangement.per => screenSaverLayout.Find(x => x.Layout == WallpaperArrangement.per)?.Wallpapers?.Find(x => item.Equals(x.Display)),
                                WallpaperArrangement.span => screenSaverLayout.Find(x => x.Layout == WallpaperArrangement.span)?.Wallpapers?.FirstOrDefault(),
                                WallpaperArrangement.duplicate => screenSaverLayout.Find(x => x.Layout == WallpaperArrangement.duplicate)?.Wallpapers?.FirstOrDefault(),
                                _ => throw new NotImplementedException(),
                            };

                            LibraryModel wallpaper = null;
                            try
                            {
                                if (screensaver is not null)
                                    wallpaper = wallpaperLibraryFactory.CreateFromDirectory(screensaver.LivelyInfoPath);
                            }
                            catch (Exception ex)
                            {
                                Logger.Error($"Screensaver {screensaver?.LivelyInfoPath} loading failed. | {ex}");
                                // 从集合中移除屏幕保护程序，但不将状态保存到磁盘，因为此处不需要（出于性能考虑）。 
                                switch (userSettings.Settings.ScreensaverArragement)
                                {
                                    case WallpaperArrangement.per:
                                        if (screensaver is not null)
                                            screenSaverLayout?.Find(x => x.Layout == WallpaperArrangement.per)?.Wallpapers?.Remove(screensaver);
                                        break;
                                    case WallpaperArrangement.span:
                                        screenSaverLayout?.RemoveAll(x => x.Layout == WallpaperArrangement.span);
                                        break;
                                    case WallpaperArrangement.duplicate:
                                        screenSaverLayout?.RemoveAll(x => x.Layout == WallpaperArrangement.duplicate);
                                        break;
                                    default:
                                        throw new NotImplementedException();
                                }
                            }

                            ScreenItems.Add(new ScreenLayoutModel(item,
                                string.IsNullOrEmpty(wallpaper?.PreviewClipPath) ? wallpaper?.ThumbnailPath : wallpaper.PreviewClipPath,
                                null,
                            string.Empty));
                        }
                    }
                    break;
                default:
                    throw new NotImplementedException();
            }
            // 如果显示配置发生变化，则回退到默认选择。
            SelectedItem = ScreenItems.FirstOrDefault(x => x.Screen.Equals(SelectedDisplay)) 
                ?? ScreenItems.FirstOrDefault(x => x.Screen.Equals(userSettings.Settings.SelectedDisplay))
                ?? ScreenItems.FirstOrDefault(x => x.Screen.IsPrimary);
        }

        private void UpdateScreensaverConfigFile()
        {
            JsonStorage<List<ScreenSaverLayoutModel>>.StoreData(Constants.CommonPaths.ScreenSaverLayoutPath, screenSaverLayout);
        }

        private static List<ScreenSaverLayoutModel> GetScreensaverConfigFile()
        {
            try
            {
                if (File.Exists(Constants.CommonPaths.ScreenSaverLayoutPath))
                    return JsonStorage<List<ScreenSaverLayoutModel>>.LoadData(Constants.CommonPaths.ScreenSaverLayoutPath);
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
            }
            return [];
        }

        private void UpdateSettingsConfigFile()
        {
            dispatcher.TryEnqueue(userSettings.Save<SettingsModel>);
        }
    }
}
