#nullable enable
using System;
using System.Threading;
using Microsoft.UI.Xaml;

namespace AuraShield.Services
{
    public class ThemeSchedulerService : IDisposable
    {
        private static ThemeSchedulerService? _instance;
        public static ThemeSchedulerService Instance => _instance ??= new ThemeSchedulerService();

        private Timer? _timer;
        private readonly TimeSpan _interval = TimeSpan.FromMinutes(1);
        private readonly SunTimesService _sunTimesService = new();
        private bool _lastAppliedIsDark;
        private bool _hasApplied;

        public void Start()
        {
            Stop();
            _hasApplied = false;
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
                return;

            string mode = ThemeService.GetScheduleMode();
            TimeSpan now = DateTime.Now.TimeOfDay;
            TimeSpan startTime;
            TimeSpan endTime;

            if (mode == "SunriseSunset")
            {
                var (sunrise, sunset, cachedDate) = ThemeService.GetCachedSunTimes();
                if (cachedDate.Date != DateTime.Today)
                {
                    var (lat, lon, _) = ThemeService.GetSavedLocation();
                    if (lat != 0 || lon != 0)
                    {
                        var sunTimes = _sunTimesService.CalculateSunTimes(lat, lon, DateTime.Today);
                        sunrise = sunTimes.Sunrise;
                        sunset = sunTimes.Sunset;
                        ThemeService.SaveCachedSunTimes(sunrise, sunset, DateTime.Today);
                    }
                    else
                    {
                        return;
                    }
                }

                startTime = sunset;
                endTime = sunrise;
            }
            else
            {
                startTime = ThemeService.GetDarkModeStartTime();
                endTime = ThemeService.GetDarkModeEndTime();
            }

            bool isDark;
            if (startTime < endTime)
                isDark = now >= startTime && now < endTime;
            else
                isDark = now >= startTime || now < endTime;

            // Skip if we already applied this exact state
            if (_hasApplied && _lastAppliedIsDark == isDark)
                return;

            _lastAppliedIsDark = isDark;
            _hasApplied = true;

            ThemeService.SetWindowsSystemTheme(isDark);

            if (App.Current is App app && app.MainWindow != null)
            {
                var dispatcherQueue = app.MainWindow.DispatcherQueue;
                dispatcherQueue?.TryEnqueue(() =>
                {
                    var theme = isDark ? AppTheme.Dark : AppTheme.Light;
                    ThemeService.SetApplicationTheme(theme);
                });
            }
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
