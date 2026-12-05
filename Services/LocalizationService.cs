using System;
using System.Linq;
using System.Windows;

namespace Friends.Services
{
    public static class LocalizationService
    {
        public static string CurrentLanguage { get; private set; } = "ar";

        public static void SetLanguage(string lang)
        {
            CurrentLanguage = lang == "en" ? "en" : "ar";
            var dictUri = new Uri($"Resources/Strings.{CurrentLanguage}.xaml", UriKind.Relative);
            var newDict = new ResourceDictionary { Source = dictUri };

            var merged = Application.Current.Resources.MergedDictionaries;
            var existing = merged.FirstOrDefault(d => d.Source != null && d.Source.OriginalString.Contains("Resources/Strings."));
            if (existing != null)
            {
                merged.Remove(existing);
            }
            merged.Add(newDict);

            if (Application.Current.MainWindow != null)
            {
                Application.Current.MainWindow.FlowDirection =
                    CurrentLanguage == "ar" ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            }
        }

        public static void ToggleLanguage()
        {
            SetLanguage(CurrentLanguage == "ar" ? "en" : "ar");
        }
    }
}
