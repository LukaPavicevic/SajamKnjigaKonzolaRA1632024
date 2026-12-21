using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows;

namespace SajamKnjigaWPFRA1632024.Services
{
    public static class LocalizationService
    {
        public static string CurrentCulture { get; private set; } = "sr-RS";

        public static event Action? LanguageChanged;

        public static void SetLanguage(string cultureCode)
        {
            CurrentCulture = cultureCode;

            var culture = new CultureInfo(cultureCode);
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            string fileName = cultureCode.StartsWith("en", StringComparison.OrdinalIgnoreCase)
                ? "Strings.en.xaml"
                : "Strings.sr.xaml";

            var dict = new ResourceDictionary
            {
                Source = new Uri($"/Resources/{fileName}", UriKind.Relative)
            };

            var merged = Application.Current.Resources.MergedDictionaries;
            var existing = merged.FirstOrDefault(d =>
                d.Source != null && d.Source.OriginalString.Contains("Strings."));

            if (existing != null)
                merged.Remove(existing);

            merged.Add(dict);
            LanguageChanged?.Invoke();
        }

        public static string GetString(string key)
        {
            if (Application.Current.TryFindResource(key) is string value)
                return value;
            return key;
        }
    }
}
