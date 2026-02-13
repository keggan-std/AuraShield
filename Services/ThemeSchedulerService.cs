#nullable enable
using System;
using System.Threading;
using Microsoft.UI.Xaml; // For ApplicationTheme
using Microsoft.UI.Xaml.Controls; // For Window (needed for App.Current.MainWindow)

namespace AuraShield.Services
{
    public class ThemeSchedulerService
    {
        private Timer? _timer;
        private TimeSpan _interval = TimeSpan.FromMinutes(1); // Check every minute

        public ThemeSchedulerService()
        {
            // The timer will be initialized and started when scheduling is enabled.
        }

        public void Start()
        {
            Stop(); // Ensure any existing timer is stopped
            _timer = new Timer(CheckThemeSchedule, null, TimeSpan.Zero, _interval);
        }

        public void Stop()
        {
            _timer?.Dispose();
            _timer = null;
        }

        private void CheckThemeSchedule(object? state)
        {
            if (!ThemeService.GetIsScheduleEnabled())
            {
                Stop(); // Stop the timer if scheduling is disabled
                return;
            }

            AppTheme currentAppThemeSetting = ThemeService.GetSavedTheme();

            // Only proceed if the user has selected 'Default' for scheduled changes
            // or if the currently applied theme is not the scheduled one.
            if (currentAppThemeSetting == AppTheme.Default)
            {
                TimeSpan now = DateTime.Now.TimeOfDay;
                TimeSpan startTime = ThemeService.GetDarkModeStartTime();
                TimeSpan endTime = ThemeService.GetDarkModeEndTime();

                AppTheme desiredTheme = AppTheme.Light; // Default to light

                // Check if current time falls within the dark mode schedule
                if (startTime < endTime) // Dark mode within the same day (e.g., 6 PM to 6 AM is 18:00 to 06:00, not same day)
                {
                    if (now >= startTime && now < endTime)
                    {
                        desiredTheme = AppTheme.Dark;
                    }
                }
                else // Dark mode spans across midnight (e.g., 6 PM to 6 AM)
                {
                    if (now >= startTime || now < endTime)
                    {
                        desiredTheme = AppTheme.Dark;
                    }
                }

                // If the desired theme is Dark and current is Light, or vice versa
                // we should update the application theme
                ApplicationTheme currentApplicationRequestedTheme = (App.Current as App)?.RequestedTheme ?? ApplicationTheme.Light;

                if (desiredTheme == AppTheme.Dark && currentApplicationRequestedTheme != ApplicationTheme.Dark)
                {
                    // This change happens at runtime, so it might not be a full theme change
                    // for all elements immediately. A restart will ensure full theme application.
                    ThemeService.SetApplicationTheme(AppTheme.Dark);
                    // Also update title bar
                    if (App.Current is App appInstance && appInstance.MainWindow != null)
                    {
                        ThemeService.SetTitleBarTheme(appInstance.MainWindow);
                    }
                    System.Diagnostics.Debug.WriteLine($"Applying Dark Theme by schedule at {now}");
                }
                else if (desiredTheme == AppTheme.Light && currentApplicationRequestedTheme != ApplicationTheme.Light)
                {
                    ThemeService.SetApplicationTheme(AppTheme.Light);
                    if (App.Current is App appInstance && appInstance.MainWindow != null)
                    {
                        ThemeService.SetTitleBarTheme(appInstance.MainWindow);
                    }
                    System.Diagnostics.Debug.WriteLine($"Applying Light Theme by schedule at {now}");
                }
            }
        }
    }
}
