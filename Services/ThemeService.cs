#nullable enable
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Windowing;
using Microsoft.Win32;
using Windows.UI.ViewManagement;
using WinRT.Interop;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace AuraShield.Services
{
    public enum AppTheme
    {
        Default,
        Light,
        Dark
    }

    public static class ThemeService
    {
        private const string ThemeSettingKey = "AppTheme";
        private const string IsScheduleEnabledKey = "IsScheduleEnabled";
        private const string DarkModeStartTimeKey = "DarkModeStartTime";
        private const string DarkModeEndTimeKey = "DarkModeEndTime";
        private const string ScheduleModeKey = "ScheduleMode";
        private const string LocationLatKey = "LocationLat";
        private const string LocationLonKey = "LocationLon";
        private const string LocationNameKey = "LocationName";
        private const string CachedSunriseKey = "CachedSunrise";
        private const string CachedSunsetKey = "CachedSunset";
        private const string CachedSunDateKey = "CachedSunDate";

        private static readonly object _lock = new();

        private static readonly string SettingsFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AuraShield",
            "settings.json");

        private static Dictionary<string, string> LoadSettings()
        {
            lock (_lock)
            {
                try
                {
                    if (File.Exists(SettingsFilePath))
                    {
                        string json = File.ReadAllText(SettingsFilePath);
                        return JsonSerializer.Deserialize<Dictionary<string, string>>(json)
                               ?? new Dictionary<string, string>();
                    }
                }
                catch { }
                return new Dictionary<string, string>();
            }
        }

        private static void SaveSetting(string key, string value)
        {
            lock (_lock)
            {
                SaveSettingsInternal(new Dictionary<string, string> { { key, value } });
            }
        }

        private static void SaveMultiple(Dictionary<string, string> updates)
        {
            lock (_lock)
            {
                SaveSettingsInternal(updates);
            }
        }

        private static void SaveSettingsInternal(Dictionary<string, string> updates)
        {
            // Caller must hold _lock
            Dictionary<string, string> settings;
            try
            {
                if (File.Exists(SettingsFilePath))
                {
                    string existingJson = File.ReadAllText(SettingsFilePath);
                    settings = JsonSerializer.Deserialize<Dictionary<string, string>>(existingJson)
                               ?? new Dictionary<string, string>();
                }
                else
                {
                    settings = new Dictionary<string, string>();
                }
            }
            catch
            {
                settings = new Dictionary<string, string>();
            }

            foreach (var kvp in updates)
            {
                settings[kvp.Key] = kvp.Value;
            }

            string? directory = Path.GetDirectoryName(SettingsFilePath);
            if (directory != null && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingsFilePath, json);
        }

        private static string? GetSetting(string key)
        {
            var settings = LoadSettings();
            return settings.TryGetValue(key, out string? value) ? value : null;
        }

        // --- Theme ---
        public static AppTheme GetSavedTheme()
        {
            string? themeValue = GetSetting(ThemeSettingKey);
            if (themeValue != null && Enum.TryParse(themeValue, out AppTheme theme))
                return theme;
            return AppTheme.Default;
        }

        public static void SaveTheme(AppTheme theme)
        {
            SaveSetting(ThemeSettingKey, theme.ToString());
        }

        // --- Schedule Enable ---
        public static bool GetIsScheduleEnabled()
        {
            string? value = GetSetting(IsScheduleEnabledKey);
            if (value != null && bool.TryParse(value, out bool isEnabled))
                return isEnabled;
            return false;
        }

        public static void SaveIsScheduleEnabled(bool isEnabled)
        {
            SaveSetting(IsScheduleEnabledKey, isEnabled.ToString());
        }

        // --- Schedule Mode ---
        public static string GetScheduleMode()
        {
            return GetSetting(ScheduleModeKey) ?? "Manual";
        }

        public static void SaveScheduleMode(string mode)
        {
            SaveSetting(ScheduleModeKey, mode);
        }

        // --- Dark Mode Times ---
        public static TimeSpan GetDarkModeStartTime()
        {
            string? value = GetSetting(DarkModeStartTimeKey);
            if (value != null && TimeSpan.TryParse(value, out TimeSpan time))
                return time;
            return new TimeSpan(18, 0, 0);
        }

        public static void SaveDarkModeStartTime(TimeSpan time)
        {
            SaveSetting(DarkModeStartTimeKey, time.ToString());
        }

        public static TimeSpan GetDarkModeEndTime()
        {
            string? value = GetSetting(DarkModeEndTimeKey);
            if (value != null && TimeSpan.TryParse(value, out TimeSpan time))
                return time;
            return new TimeSpan(6, 0, 0);
        }

        public static void SaveDarkModeEndTime(TimeSpan time)
        {
            SaveSetting(DarkModeEndTimeKey, time.ToString());
        }

        // --- Location ---
        public static (double lat, double lon, string name) GetSavedLocation()
        {
            string? latStr = GetSetting(LocationLatKey);
            string? lonStr = GetSetting(LocationLonKey);
            string name = GetSetting(LocationNameKey) ?? string.Empty;

            if (latStr != null && lonStr != null &&
                double.TryParse(latStr, System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out double lat) &&
                double.TryParse(lonStr, System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out double lon))
            {
                return (lat, lon, name);
            }
            return (0, 0, string.Empty);
        }

        public static void SaveLocation(double lat, double lon, string name)
        {
            SaveMultiple(new Dictionary<string, string>
            {
                { LocationLatKey, lat.ToString(System.Globalization.CultureInfo.InvariantCulture) },
                { LocationLonKey, lon.ToString(System.Globalization.CultureInfo.InvariantCulture) },
                { LocationNameKey, name }
            });
        }

        // --- Cached Sun Times ---
        public static (TimeSpan sunrise, TimeSpan sunset, DateTime date) GetCachedSunTimes()
        {
            string? sunriseStr = GetSetting(CachedSunriseKey);
            string? sunsetStr = GetSetting(CachedSunsetKey);
            string? dateStr = GetSetting(CachedSunDateKey);

            if (sunriseStr != null && sunsetStr != null && dateStr != null &&
                TimeSpan.TryParse(sunriseStr, out TimeSpan sunrise) &&
                TimeSpan.TryParse(sunsetStr, out TimeSpan sunset) &&
                DateTime.TryParse(dateStr, out DateTime date))
            {
                return (sunrise, sunset, date);
            }
            return (TimeSpan.Zero, TimeSpan.Zero, DateTime.MinValue);
        }

        public static void SaveCachedSunTimes(TimeSpan sunrise, TimeSpan sunset, DateTime date)
        {
            SaveMultiple(new Dictionary<string, string>
            {
                { CachedSunriseKey, sunrise.ToString() },
                { CachedSunsetKey, sunset.ToString() },
                { CachedSunDateKey, date.ToString("yyyy-MM-dd") }
            });
        }

        // --- Windows System Theme ---
        public static void SetWindowsSystemTheme(bool isDark)
        {
            try
            {
                int value = isDark ? 0 : 1;
                using var key = Registry.CurrentUser.OpenSubKey(
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\Themes\Personalize", true);
                if (key != null)
                {
                    key.SetValue("AppsUseLightTheme", value, RegistryValueKind.DWord);
                    key.SetValue("SystemUsesLightTheme", value, RegistryValueKind.DWord);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error setting Windows system theme: {ex.Message}");
            }
        }

        // --- App Theme Application ---
        public static void SetApplicationTheme(AppTheme theme)
        {
            if (App.Current is not App app) return;

            ElementTheme elementTheme = theme switch
            {
                AppTheme.Light => ElementTheme.Light,
                AppTheme.Dark => ElementTheme.Dark,
                _ => ElementTheme.Default
            };

            if (app.MainWindow?.Content is FrameworkElement rootElement)
            {
                rootElement.RequestedTheme = elementTheme;
                SetTitleBarTheme(app.MainWindow);
            }
            else
            {
                if (theme == AppTheme.Dark)
                    app.RequestedTheme = ApplicationTheme.Dark;
                else if (theme == AppTheme.Light)
                    app.RequestedTheme = ApplicationTheme.Light;
            }
        }

        public static bool IsSystemDarkTheme()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\Themes\Personalize");
                if (key != null)
                {
                    object? val = key.GetValue("AppsUseLightTheme");
                    if (val is int intVal)
                        return intVal == 0;
                }
            }
            catch { }

            var uiSettings = new UISettings();
            var color = uiSettings.GetColorValue(UIColorType.Background);
            double luminance = (0.2126 * color.R + 0.7152 * color.G + 0.0722 * color.B) / 255;
            return luminance < 0.5;
        }

        public static void SetTitleBarTheme(Window window)
        {
            if (window == null) return;

            IntPtr hWnd = WindowNative.GetWindowHandle(window);
            WindowId windowId = Win32Interop.GetWindowIdFromWindow(hWnd);
            AppWindow? appWindow = AppWindow.GetFromWindowId(windowId);

            if (appWindow?.TitleBar != null)
            {
                var titleBar = appWindow.TitleBar;
                titleBar.ExtendsContentIntoTitleBar = true;

                bool isDark;
                if (window.Content is FrameworkElement root)
                {
                    if (root.RequestedTheme == ElementTheme.Default)
                        isDark = IsSystemDarkTheme();
                    else
                        isDark = root.RequestedTheme == ElementTheme.Dark;
                }
                else
                {
                    isDark = (App.Current as App)?.RequestedTheme == ApplicationTheme.Dark;
                }

                titleBar.PreferredTheme = isDark ? TitleBarTheme.Dark : TitleBarTheme.Light;
                titleBar.ButtonBackgroundColor = Colors.Transparent;
                titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
            }
        }
    }
}
