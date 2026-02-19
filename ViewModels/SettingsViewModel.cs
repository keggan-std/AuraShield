#nullable enable
using AuraShield.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Threading.Tasks;

namespace AuraShield.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        private readonly LocationService _locationService = new();
        private readonly SunTimesService _sunTimesService = new();

        [ObservableProperty]
        public partial AppTheme SelectedTheme { get; set; }

        [ObservableProperty]
        public partial bool IsScheduleEnabled { get; set; }

        [ObservableProperty]
        public partial TimeSpan DarkModeStartTime { get; set; }

        [ObservableProperty]
        public partial TimeSpan DarkModeEndTime { get; set; }

        [ObservableProperty]
        public partial string ThemeScheduleMode { get; set; }

        [ObservableProperty]
        public partial string LocationDisplayName { get; set; }

        [ObservableProperty]
        public partial string SunriseTimeText { get; set; }

        [ObservableProperty]
        public partial string SunsetTimeText { get; set; }

        [ObservableProperty]
        public partial bool IsDetectingLocation { get; set; }

        public SettingsViewModel()
        {
            SelectedTheme = ThemeService.GetSavedTheme();
            IsScheduleEnabled = ThemeService.GetIsScheduleEnabled();
            DarkModeStartTime = ThemeService.GetDarkModeStartTime();
            DarkModeEndTime = ThemeService.GetDarkModeEndTime();
            ThemeScheduleMode = ThemeService.GetScheduleMode();
            LocationDisplayName = string.Empty;
            SunriseTimeText = "--:--";
            SunsetTimeText = "--:--";

            LoadSavedLocationAndSunTimes();

            PropertyChanged += (s, e) =>
            {
                switch (e.PropertyName)
                {
                    case nameof(IsScheduleEnabled):
                        ThemeService.SaveIsScheduleEnabled(IsScheduleEnabled);
                        if (IsScheduleEnabled)
                            ThemeSchedulerService.Instance.Start();
                        else
                            ThemeSchedulerService.Instance.Stop();
                        break;
                    case nameof(DarkModeStartTime):
                        ThemeService.SaveDarkModeStartTime(DarkModeStartTime);
                        break;
                    case nameof(DarkModeEndTime):
                        ThemeService.SaveDarkModeEndTime(DarkModeEndTime);
                        break;
                    case nameof(ThemeScheduleMode):
                        ThemeService.SaveScheduleMode(ThemeScheduleMode);
                        break;
                }
            };
        }

        private void LoadSavedLocationAndSunTimes()
        {
            var (lat, lon, name) = ThemeService.GetSavedLocation();
            if (string.IsNullOrEmpty(name)) return;

            LocationDisplayName = name;
            var (sunrise, sunset, date) = ThemeService.GetCachedSunTimes();
            if (date.Date == DateTime.Today)
            {
                SunriseTimeText = sunrise.ToString(@"hh\:mm");
                SunsetTimeText = sunset.ToString(@"hh\:mm");
            }
            else if (lat != 0 || lon != 0)
            {
                var sunTimes = _sunTimesService.CalculateSunTimes(lat, lon, DateTime.Today);
                SunriseTimeText = sunTimes.Sunrise.ToString(@"hh\:mm");
                SunsetTimeText = sunTimes.Sunset.ToString(@"hh\:mm");
                ThemeService.SaveCachedSunTimes(sunTimes.Sunrise, sunTimes.Sunset, DateTime.Today);
            }
        }

        [RelayCommand]
        private void ChangeTheme(AppTheme newTheme)
        {
            if (SelectedTheme == newTheme) return;

            SelectedTheme = newTheme;
            ThemeService.SaveTheme(newTheme);
            ThemeService.SetApplicationTheme(newTheme);
        }

        [RelayCommand]
        private async Task DetectLocationAsync()
        {
            IsDetectingLocation = true;
            try
            {
                var result = await _locationService.GetLocationAsync();
                if (result != null)
                {
                    ThemeService.SaveLocation(result.Latitude, result.Longitude, result.DisplayName);
                    LocationDisplayName = result.DisplayName;

                    var sunTimes = _sunTimesService.CalculateSunTimes(result.Latitude, result.Longitude, DateTime.Today);
                    SunriseTimeText = sunTimes.Sunrise.ToString(@"hh\:mm");
                    SunsetTimeText = sunTimes.Sunset.ToString(@"hh\:mm");
                    ThemeService.SaveCachedSunTimes(sunTimes.Sunrise, sunTimes.Sunset, DateTime.Today);
                }
                else
                {
                    LocationDisplayName = "Detection failed";
                }
            }
            finally
            {
                IsDetectingLocation = false;
            }
        }
    }
}
