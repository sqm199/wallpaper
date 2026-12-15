using Lively.Models;
using Newtonsoft.Json;
using System.Globalization;
using System.IO;

namespace Lively.Common.Helpers
{
    public static class LivelyInfoUtil
    {
        public static LivelyInfoModel? GetLocalized(string locPath, string languageCode = "")
        {
            if (!File.Exists(locPath))
                return null;

            LivelyInfoLocalizationFile loc;
            try
            {
                loc = JsonConvert.DeserializeObject<LivelyInfoLocalizationFile>(File.ReadAllText(locPath));
            }
            catch
            {
                return null;
            }

            if (loc?.Languages is null)
                return null;

            // 未设置时 ApplicationLanguages.PrimaryLanguageOverride 为空 / 使用系统默认值。
            languageCode = string.IsNullOrEmpty(languageCode) ? CultureInfo.CurrentUICulture.Name : languageCode;
            // 先尝试精确匹配，例如：zh-CN
            if (!loc.Languages.TryGetValue(languageCode, out var lang))
            {
                // 尝试回退到基础语言，例如：zh
                var baseLang = languageCode.Split('-')[0];
                if (!loc.Languages.TryGetValue(baseLang, out lang))
                    return null;
            }
            return lang;
        }
    }
}
