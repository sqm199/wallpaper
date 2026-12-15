using Lively.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace Lively.Common
{
    public static class Languages
    {
        private readonly static LanguageModel[] supportedLanguages = [
            new LanguageModel("English", "en-US"),
            new LanguageModel("日本語", "ja-JP"), // 日语
            new LanguageModel("中文", "zh-CN"), // 中文（简体）
            new LanguageModel("中文 (繁體)", "zh-Hant"), // 中文（繁体）
            new LanguageModel("한국어", "ko-KR"), // 韩语
            new LanguageModel("Pусский", "ru-RU"), // 俄语
            new LanguageModel("Українська", "uk-UA"), // 乌克兰语
            new LanguageModel("Español (España)", "es-ES"), // 西班牙语
            new LanguageModel("Español (México)", "es-MX"), // 西班牙语（墨西哥）
            new LanguageModel("Italiano", "it-IT"), // 意大利语
            new LanguageModel("عربى", "ar-AE"), // 阿拉伯语（阿拉伯联合酋长国）
            new LanguageModel("فارسی", "fa-IR"), // 波斯语
            new LanguageModel("עִברִית", "he-IL"), // 希伯来语
            new LanguageModel("Français", "fr-FR"), // 法语
            new LanguageModel("Deutsch", "de-DE"), // 德语
            new LanguageModel("Polski", "pl-PL"), // 波兰语
            new LanguageModel("Português (Portugal)", "pt-PT"),// 葡萄牙语（葡萄牙）
            new LanguageModel("Português (Brasil)", "pt-BR"), // 葡萄牙语（巴西）
            new LanguageModel("Filipino", "fil-PH"), // 菲律宾语
            new LanguageModel("Finnish", "fi-FI"), // 芬兰语
            new LanguageModel("Bahasa Indonesia", "id-ID"), // 印度尼西亚语
            new LanguageModel("Magyar", "hu-HU"), // 匈牙利语
            new LanguageModel("Svenska", "sv-SE"), // 瑞典语
            new LanguageModel("Bahasa Melayu", "ms-MY"), // 马来语
            new LanguageModel("Nederlands", "nl-NL"), // 荷兰语
            new LanguageModel("Tiếng Việt", "vi-VN"), // 越南语
            new LanguageModel("Català", "ca-ES"), // 加泰罗尼亚语
            new LanguageModel("Türkçe", "tr-TR"), // 土耳其语
            new LanguageModel("Српски језик", "sr-Latn"), // 塞尔维亚语（拉丁字母）
            new LanguageModel("Српска ћирилица", "sr-Cyrl"), //塞尔维亚语（西里尔字母）
            new LanguageModel("Ελληνικά", "el-GR"), // 希腊语
            new LanguageModel("हिन्दी", "hi-IN"), // 印地语
            new LanguageModel("Azərbaycan", "az-Latn"), // 阿塞拜疆语（拉丁字母）
            new LanguageModel("Čeština", "cs-CZ"), // 捷克语
            new LanguageModel("Български", "bg-BG"), // 保加利亚语
            new LanguageModel("Norwegian Bokmål", "nb-NO"), //挪威语
            new LanguageModel("Lietuvių", "lt-LT"), //立陶宛语
            new LanguageModel("Afrikaans", "af-ZA"), // 南非荷兰语
            new LanguageModel("Dansk", "da-DK"), // 丹麦语
            new LanguageModel("беларуская мова", "be-BY"), // 白俄罗斯语
            new LanguageModel("Galego", "gl-ES"), // 加利西亚语（西班牙）
            new LanguageModel("қазақ тілі", "kk-KZ"), // 哈萨克语（哈萨克斯坦）
            new LanguageModel("မြန်မာဘာသာ", "my-MM"), // 缅甸语
            new LanguageModel("slovenčina", "sk-SK"), // 斯洛伐克语（斯洛伐克）
            new LanguageModel("Gaeilge", "ga-IE"), // 爱尔兰语
            new LanguageModel("Română", "ro-RO"), // 罗马尼亚语
            new LanguageModel("বাংলা", "bn-BD"), // 孟加拉语
        ];

        public static ReadOnlyCollection<LanguageModel> SupportedLanguages => Array.AsReadOnly(supportedLanguages);
    }
}
