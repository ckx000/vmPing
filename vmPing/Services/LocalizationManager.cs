using System;
using System.Collections.Generic;
using System.Globalization;
using vmPing.Properties;

namespace vmPing.Services
{
    internal static class LocalizationManager
    {
        public const string DefaultLanguage = "en";

        // Use native names so users can find their language in any UI.
        public static IReadOnlyDictionary<string, string> Languages { get; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [DefaultLanguage] = "English",
                ["zh-CN"] = "简体中文"
            };

        public static string Normalize(string language)
        {
            return language != null && Languages.ContainsKey(language)
                ? CultureInfo.GetCultureInfo(language).Name
                : DefaultLanguage;
        }

        public static void Apply(string language)
        {
            // Override only the app's strings. Keep the user's date and number formats.
            Strings.Culture = CultureInfo.GetCultureInfo(Normalize(language));
        }
    }
}
