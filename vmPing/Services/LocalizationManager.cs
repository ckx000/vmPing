using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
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

#if PORTABLE
        static LocalizationManager()
        {
            AppDomain.CurrentDomain.AssemblyResolve += ResolveSatellite;
        }

        private static Assembly ResolveSatellite(object sender, ResolveEventArgs args)
        {
            var name = new AssemblyName(args.Name);
            if (name.Name != "vmPing.resources" || string.IsNullOrEmpty(name.CultureName))
            {
                return null;
            }

            var app = typeof(LocalizationManager).Assembly;
            using (var stream = app.GetManifestResourceStream($"vmPing.resources.{name.CultureName}.dll"))
            {
                if (stream == null) return null;
                using (var reader = new System.IO.BinaryReader(stream))
                {
                    return Assembly.Load(reader.ReadBytes((int)stream.Length));
                }
            }
        }
#endif

        // vmPing.xml is optional. A user can launch repeatedly without ever saving settings.
        public static string LanguageWithoutConfig(string directory)
        {
            string marker = Path.Combine(directory, "first-run.completed");
            if (File.Exists(marker))
            {
                return DefaultLanguage;
            }

            try
            {
                Directory.CreateDirectory(directory);
                // Only one instance should use the system language on simultaneous launches.
                using (File.Open(marker, FileMode.CreateNew, FileAccess.Write))
                {
                    return Normalize(CultureInfo.CurrentUICulture.Name);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException
                || ex is System.Security.SecurityException)
            {
                // Another instance won the race or the profile is read-only.
                return DefaultLanguage;
            }
        }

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
