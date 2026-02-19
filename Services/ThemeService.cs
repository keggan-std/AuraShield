#nullable enable
using Microsoft.UI; // Added for Colors, WindowId
using Microsoft.UI.Xaml;
using Microsoft.UI.Windowing;
using Windows.UI.ViewManagement;
using Windows.UI; // For UIColorType.Background
using WinRT.Interop;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace AuraShield.Services
{
    public enum AppTheme
    {
        Default, // Follow system theme
        Light,
        Dark
    }

    public static class ThemeService
    {
        private const string ThemeSettingKey = "AppTheme";
        private const string IsScheduleEnabledKey = "IsScheduleEnabled";
        private const string DarkModeStartTimeKey = "DarkModeStartTime";
        private const string DarkModeEndTimeKey = "DarkModeEndTime";

        private static readonly string SettingsFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AuraShield",
            "settings.json");

        private static Dictionary<string, string> LoadSettings()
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
            catch
            {
                // If the file is corrupted, start fresh
            }
            return new Dictionary<string, string>();
        }

        private static void SaveSetting(string key, string value)
        {
            var settings = LoadSettings();
            settings[key] = value;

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

        /// <summary>
        /// Gets the currently saved theme preference.
        /// </summary>
        public static AppTheme GetSavedTheme()
        {
            string? themeValue = GetSetting(ThemeSettingKey);
            if (themeValue != null && Enum.TryParse(themeValue, out AppTheme theme))
            {
                return theme;
            }
            return AppTheme.Default; // Default to system theme if not set or invalid
        }

        /// <summary>
        /// Saves the theme preference.
        /// </summary>
        public static void SaveTheme(AppTheme theme)
        {
            SaveSetting(ThemeSettingKey, theme.ToString());
        }

        /// <summary>
        /// Gets whether scheduled theme change is enabled.
        /// </summary>
        public static bool GetIsScheduleEnabled()
        {
            string? value = GetSetting(IsScheduleEnabledKey);
            if (value != null && bool.TryParse(value, out bool isEnabled))
            {
                return isEnabled;
            }
            return false; // Default to disabled
        }

        /// <summary>
        /// Saves whether scheduled theme change is enabled.
        /// </summary>
        public static void SaveIsScheduleEnabled(bool isEnabled)
        {
            SaveSetting(IsScheduleEnabledKey, isEnabled.ToString());
        }

        /// <summary>
        /// Gets the saved dark mode start time.
        /// </summary>
        public static TimeSpan GetDarkModeStartTime()
        {
            string? value = GetSetting(DarkModeStartTimeKey);
            if (value != null && TimeSpan.TryParse(value, out TimeSpan time))
            {
                return time;
            }
            return new TimeSpan(18, 0, 0); // Default to 6 PM
        }

        /// <summary>
        /// Saves the dark mode start time.
        /// </summary>
        public static void SaveDarkModeStartTime(TimeSpan time)
        {
            SaveSetting(DarkModeStartTimeKey, time.ToString());
        }

        /// <summary>
        /// Gets the saved dark mode end time.
        /// </summary>
        public static TimeSpan GetDarkModeEndTime()
        {
            string? value = GetSetting(DarkModeEndTimeKey);
            if (value != null && TimeSpan.TryParse(value, out TimeSpan time))
            {
                return time;
            }
            return new TimeSpan(6, 0, 0); // Default to 6 AM
        }

        /// <summary>
        /// Saves the dark mode end time.
        /// </summary>
        public static void SaveDarkModeEndTime(TimeSpan time)
        {
            SaveSetting(DarkModeEndTimeKey, time.ToString());
        }

        /// <summary>
        /// Applies the specified theme. At startup (before window creation), sets
        /// Application.RequestedTheme. At runtime, sets the theme on the window's
        /// root FrameworkElement and updates the title bar.
        /// </summary>
        public static void SetApplicationTheme(AppTheme theme)
        {
            if (App.Current is not App app) return;

            ElementTheme elementTheme = theme switch
            {
                AppTheme.Light => ElementTheme.Light,
                AppTheme.Dark => ElementTheme.Dark,
                _ => GetSystemTheme()
            };

            if (app.MainWindow?.Content is FrameworkElement rootElement)
            {
                // Runtime: apply on root element (Application.RequestedTheme is immutable after window creation)
                rootElement.RequestedTheme = elementTheme;
                SetTitleBarTheme(app.MainWindow);
            }
            else
            {
                // Startup: set on Application before window is created
                app.RequestedTheme = elementTheme == ElementTheme.Dark
                    ? ApplicationTheme.Dark
                    : ApplicationTheme.Light;
            }
        }

        /// <summary>
        /// Gets the current system theme (Light or Dark).
        /// </summary>
        public static ElementTheme GetSystemTheme()
        {
            var uiSettings = new UISettings();
            var color = uiSettings.GetColorValue(UIColorType.Background);

            // Using luminance to determine if the background color is dark or light
            double luminance = (0.2126 * color.R + 0.7152 * color.G + 0.0722 * color.B) / 255;

            return luminance < 0.5 ? ElementTheme.Dark : ElementTheme.Light;
        }

        /// <summary>
        /// Applies the current application theme to the window title bar.
        /// </summary>
        /// <param name="window">The active WinUI window.</param>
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

                // Derive theme from the root element (reflects runtime changes)
                // rather than Application.RequestedTheme (which is immutable after startup)
                bool isDark = window.Content is FrameworkElement root
                    ? root.RequestedTheme == ElementTheme.Dark
                    : (App.Current as App)?.RequestedTheme == ApplicationTheme.Dark;

                titleBar.PreferredTheme = isDark ? TitleBarTheme.Dark : TitleBarTheme.Light;
                titleBar.ButtonBackgroundColor = Colors.Transparent;
                titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
            }
        }
    }
}
