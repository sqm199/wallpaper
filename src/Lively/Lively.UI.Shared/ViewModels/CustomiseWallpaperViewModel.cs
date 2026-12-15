using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lively.Common;
using Lively.Common.Helpers;
using Lively.Common.Services;
using Lively.Grpc.Client;
using Lively.Models;
using Lively.Models.Enums;
using Lively.Models.LivelyControls;
using Lively.Models.Message;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;

namespace Lively.UI.Shared.ViewModels
{
    public partial class CustomiseWallpaperViewModel : ObservableObject
    {
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();
        private readonly IDesktopCoreClient desktopCore;
        private readonly IDisplayManagerClient displayManager;
        private readonly IUserSettingsClient userSettings;
        private readonly IDispatcherService dispatcher;

        private Dictionary<string, ControlModel> livelyControlsCopy;
        private DisplayMonitor currentScreen;
        private string currentFilePath;

        public CustomiseWallpaperViewModel(IDesktopCoreClient desktopCore,
            IDisplayManagerClient displayManager,
            IDispatcherService dispatcher,
            IUserSettingsClient userSettings)
        {
            this.desktopCore = desktopCore;
            this.displayManager = displayManager;
            this.userSettings = userSettings;
            this.dispatcher = dispatcher;
        }

        public void Load(LibraryModel model)
        {
            IsLoaded = false;
            ErrorText = InfoText = null;

            try
            {
                this.Model = model;
                // 我们创建 LivelyProperties.json 文件的副本，并改为修改该副本。
                (this.currentFilePath, this.currentScreen) = CreatePropertyCopy(model, userSettings.Settings.WallpaperArrangement, userSettings.Settings.SelectedDisplay);

                var livelyControls = LivelyPropertyUtil.GetControls(this.currentFilePath);
                LivelyPropertyUtil.LocalizeControls(model.LivelyPropertyLocalizationPath, livelyControls, userSettings.Settings.Language);
                this.Controls = new ObservableCollection<ControlModel>(livelyControls.Values);

                // 用于检查值变化并更新存储文件。
                this.livelyControlsCopy = LivelyPropertyUtil.GetControls(this.currentFilePath);

                if (livelyControls.Count == 0)
                    InfoText = "No control(s) defined.";

                IsLoaded = true;
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
                ErrorText = ex.Message;
            }
        }

        [ObservableProperty]
        private LibraryModel model;

        [ObservableProperty]
        private ObservableCollection<ControlModel> controls;

        [ObservableProperty]
        private bool isLoaded;

        [ObservableProperty]
        private string errorText;

        [ObservableProperty]
        private string infoText;

        [RelayCommand]
        private void Button(ControlModel control)
        {
            if (control is null)
                return;

            var button = control as ButtonModel;
            WallpaperSendMsg(new LivelyButton() { Name = button.Name });
        }

        [RelayCommand]
        private void SliderValueChanged(ControlModel control)
        {
            if (control is null)
                return;

            var slider = control as SliderModel;
            var copy = livelyControlsCopy[slider.Name] as SliderModel;
            if (copy.Value == slider.Value)
                return;

            WallpaperSendMsg(new LivelySlider() { Name = slider.Name, Value = slider.Value, Step = slider.Step });
            copy.Value = slider.Value;
        }

        [RelayCommand]
        private void ColorPickerValueChanged(ControlModel control)
        {
            if (control is null)
                return;

            var colorPicker = control as ColorPickerModel;
            var copy = livelyControlsCopy[colorPicker.Name] as ColorPickerModel;
            if (copy.Value == colorPicker.Value)
                return;

            WallpaperSendMsg(new LivelyColorPicker() { Name = colorPicker.Name, Value = colorPicker.Value });
            copy.Value = colorPicker.Value;
        }

        [RelayCommand]
        private void TextboxValueChanged(ControlModel control)
        {
            if (control is null)
                return;

            var textBox = control as TextboxModel;
            var copy = livelyControlsCopy[textBox.Name] as TextboxModel;
            if (copy.Value == textBox.Value)
                return;

            WallpaperSendMsg(new LivelyTextBox() { Name = textBox.Name, Value = textBox.Value });
            copy.Value = textBox.Value;
        }

        [RelayCommand]
        private void CheckboxValueChanged(ControlModel control)
        {
            if (control is null)
                return;

            var checkBox = control as CheckboxModel;
            var copy = livelyControlsCopy[checkBox.Name] as CheckboxModel;
            if (copy.Value == checkBox.Value)
                return;

            WallpaperSendMsg(new LivelyCheckbox() { Name = checkBox.Name, Value = checkBox.Value });
            copy.Value = checkBox.Value;
        }

        [RelayCommand]
        private void DropdownValueChanged(ControlModel control)
        {
            if (control is null)
                return;

            switch (control)
            {
                case DropdownModel dropDown:
                    {
                        var copy = livelyControlsCopy[dropDown.Name] as DropdownModel;
                        if (copy.Value == dropDown.Value)
                            return;

                        WallpaperSendMsg(new LivelyDropdown() { Name = dropDown.Name, Value = dropDown.Value });
                        copy.Value = dropDown.Value;
                    }
                    break;
                case ScalerDropdownModel scalerDropdown:
                    {
                        var copy = livelyControlsCopy[scalerDropdown.Name] as ScalerDropdownModel;
                        if (copy.Value == scalerDropdown.Value)
                            return;

                        WallpaperSendMsg(new LivelyDropdownScaler() { Name = scalerDropdown.Name, Value = scalerDropdown.Value });
                        copy.Value = scalerDropdown.Value;
                    }
                    break;
                case FolderDropdownModel folderDropdown:
                    {
                        var copy = livelyControlsCopy[folderDropdown.Name] as FolderDropdownModel;
                        if (copy.Value == folderDropdown.Value)
                            return;

                        // 未选择项目或文件缺失时为 null。
                        var relativeFilePath = folderDropdown.Value is null || folderDropdown.Folder is null ? null : Path.Combine(folderDropdown.Folder, folderDropdown.Value);
                        WallpaperSendMsg(new LivelyFolderDropdown() { Name = folderDropdown.Name, Value = relativeFilePath });
                        copy.Value = folderDropdown.Value;
                    }
                    break;
            }
        }

        [RelayCommand]
        private void RestoreDefault()
        {
            try
            {
                File.Copy(Model.LivelyPropertyPath, currentFilePath, true);
                WallpaperSendMsg(new LivelyButton() { Name = "lively_default_settings_reload", IsDefault = true });
                Load(Model);
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
            }
        }

        public void OnClose()
        {
            if (!IsLoaded)
                return;

            UpdatePropertyFile();
        }

        private void UpdatePropertyFile()
        {
            try
            {
                var serializedJson = JsonConvert.SerializeObject(livelyControlsCopy, Formatting.Indented);
                File.WriteAllText(currentFilePath, serializedJson);
            }
            catch (Exception e)
            {
                Logger.Error(e.ToString());
            }
        }

        private void WallpaperSendMsg(IpcMessage msg)
        {
            _ = dispatcher.TryEnqueue(() =>
            {
                switch (userSettings.Settings.WallpaperArrangement)
                {
                    case WallpaperArrangement.per:
                        desktopCore.SendMessageWallpaper(currentScreen, Model, msg);
                        break;
                    case WallpaperArrangement.span:
                    case WallpaperArrangement.duplicate:
                        desktopCore.SendMessageWallpaper(Model, msg);
                        break;
                }
            });
        }

        /// <summary>
        /// 获取 LivelyProperties.json 副本文件路径及对应的屏幕逻辑。
        /// </summary>
        /// <param name="obj">LibraryModel 对象</param>
        /// <returns></returns>
        private (string filePath, DisplayMonitor screen) CreatePropertyCopy(LibraryModel obj, WallpaperArrangement arrangement, DisplayMonitor selectedScreen)
        {
            if (obj.LivelyPropertyPath == null)
                throw new ArgumentException("Customisation not supported.");

            string propertyCopyPath = null;
            DisplayMonitor wallpaperScreen = null;
            var items = desktopCore.Wallpapers.Where(x => x.LivelyInfoFolderPath == obj.LivelyInfoFolderPath);
            if (!items.Any())
            {
                // 仅在壁纸未运行时创建文件；启动壁纸时，Core 会为我们创建该文件。
                wallpaperScreen = selectedScreen;
                var dataFolder = Path.Combine(userSettings.Settings.WallpaperDir, Constants.CommonPartialPaths.WallpaperSettingsDir);
                //在 SaveData/wpdata/ 中创建以壁纸文件夹名命名的目录，并将 livelyproperties.json 复制到其中。
                //后续修改都针对该副本文件进行。
                string wallpaperDataDirectoryPath = null;
                switch (arrangement)
                {
                    case WallpaperArrangement.per:
                        wallpaperDataDirectoryPath = Path.Combine(dataFolder, new DirectoryInfo(obj.LivelyInfoFolderPath).Name, wallpaperScreen.Index.ToString());
                        break;
                    case WallpaperArrangement.span:
                        wallpaperDataDirectoryPath = Path.Combine(dataFolder, new DirectoryInfo(obj.LivelyInfoFolderPath).Name, "span");
                        break;
                    case WallpaperArrangement.duplicate:
                        wallpaperDataDirectoryPath = Path.Combine(dataFolder, new DirectoryInfo(obj.LivelyInfoFolderPath).Name, "duplicate");
                        break;
                }
                Directory.CreateDirectory(wallpaperDataDirectoryPath);
                //如果未找到则复制原始文件..
                propertyCopyPath = Path.Combine(wallpaperDataDirectoryPath, "LivelyProperties.json");
                if (!File.Exists(propertyCopyPath))
                    File.Copy(obj.LivelyPropertyPath, propertyCopyPath);
            }
            else if (items.Count() == 1)
            {
                //无论选中的是哪个显示器都发送；如果壁纸运行在非选中的显示器上，则改为修改该壁纸。
                propertyCopyPath = items.First().LivelyPropertyCopyPath;
                wallpaperScreen = displayManager.DisplayMonitors.FirstOrDefault(x => x.Equals(items.First().Display));
            }
            else
            {
                switch (arrangement)
                {
                    case WallpaperArrangement.per:
                        {
                            //多屏幕时；如果找到选中的显示器则发送其路径，否则发送找到的第一个。
                            var selection = items.FirstOrDefault(x => selectedScreen.Equals(x.Display));
                            propertyCopyPath = selection != null ? selection.LivelyPropertyCopyPath : items.First().LivelyPropertyCopyPath;
                            wallpaperScreen = selection != null ? selection.Display : items.First().Display;
                        }
                        break;
                    case WallpaperArrangement.span:
                    case WallpaperArrangement.duplicate:
                        {
                            propertyCopyPath = items.First().LivelyPropertyCopyPath;
                            wallpaperScreen = items.First().Display;
                        }
                        break;
                }
            }
            return (propertyCopyPath, wallpaperScreen);
        }
    }
}
