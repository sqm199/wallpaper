using Lively.Common.Services;
using Lively.Models.Enums;
using Microsoft.Windows.Globalization;
using System;
using System.Globalization;
using Windows.ApplicationModel.Resources;
using Windows.ApplicationModel.Resources.Core;

namespace Lively.UI.WinUI.Services
{
    //参考：https://docs.microsoft.com/en-us/windows/uwp/app-resources/localize-strings-ui-manifest
    public class ResourceService : IResourceService
    {
        public event EventHandler<string> CultureChanged;
        private readonly ResourceLoader resourceLoader;

        public ResourceService()
        {
            //在代码中解析资源时使用 GetForViewIndependentUse 而不是 GetForCurrentView，因为非打包场景下没有当前视图。
            //如果在非打包场景下调用 GetForCurrentView，会出现以下异常：资源上下文可能无法在没有 CoreWindow 的线程上创建。
            resourceLoader = ResourceLoader.GetForViewIndependentUse();
        }

        public string GetString(string resource)
        {
            return resourceLoader?.GetString(resource);
        }

        public string GetString(WallpaperType type)
        {
            return type switch
            {
                WallpaperType.app => resourceLoader.GetString("TextApplication"),
                WallpaperType.unity => "Unity",
                WallpaperType.godot => "Godot",
                WallpaperType.unityaudio => "Unity",
                WallpaperType.bizhawk => "Bizhawk",
                WallpaperType.web => resourceLoader.GetString("Website/Header"),
                WallpaperType.webaudio => resourceLoader.GetString("AudioGroup/Header"),
                WallpaperType.url => resourceLoader.GetString("Website/Header"),
                WallpaperType.video => resourceLoader.GetString("TextVideo"),
                WallpaperType.gif => "Gif",
                WallpaperType.videostream => resourceLoader.GetString("TextWebStream"),
                WallpaperType.picture => resourceLoader.GetString("TextPicture"),
                //WallpaperType.heic => "HEIC",
                _ => resourceLoader.GetString("TextError"),
            };
        }

        public void SetCulture(string name)
        {
            CultureInfo culture;
            try
            {
                culture = string.IsNullOrEmpty(name) ?
                    CultureInfo.CurrentUICulture : new CultureInfo(name);
            }
            catch
            {
                // 无效的区域性设置，继续使用系统默认值。
                return;
            }

            // 设置在会话之间持久化（?.）
            // 参考：https://learn.microsoft.com/en-us/uwp/api/windows.globalization.applicationlanguages.primarylanguageoverride?view=winrt-26100
            if (string.Equals(culture.Name, ApplicationLanguages.PrimaryLanguageOverride, StringComparison.OrdinalIgnoreCase))
                return;

            // 问题：
            // 将 String.Empty（默认值）设值会报错。
            // ApplicationLanguages.Languages 列表不是有序的，参考：https://github.com/microsoft/microsoft-ui-xaml/issues/10075
            ApplicationLanguages.PrimaryLanguageOverride = culture.Name;
            // 问题：
            // 用于更新 GetString()。
            // https://github.com/microsoft/WindowsAppSDK/issues/3052
            // https://github.com/microsoft/WindowsAppSDK/issues/2806
            ResourceContext.SetGlobalQualifierValue("Language", culture.Name);

            CultureChanged?.Invoke(this, culture.Name);
        }

        public void SetSystemDefaultCulture()
        {
            SetCulture(string.Empty);
        }
    }
}
