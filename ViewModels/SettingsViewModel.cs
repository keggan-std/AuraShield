#nullable enable
using AuraShield.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuraShield.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        [ObservableProperty]
        public partial AppTheme SelectedTheme { get; set; }

        [ObservableProperty]
        public partial bool IsScheduleEnabled { get; set; }

        [ObservableProperty]
        public partial TimeSpan DarkModeStartTime { get; set; }

        [ObservableProperty]
        public partial TimeSpan DarkModeEndTime { get; set; }

        public SettingsViewModel()
        {
            // Load the initial theme settings
            SelectedTheme = ThemeService.GetSavedTheme();
            IsScheduleEnabled = ThemeService.GetIsScheduleEnabled();
            DarkModeStartTime = ThemeService.GetDarkModeStartTime();
            DarkModeEndTime = ThemeService.GetDarkModeEndTime();

            // Subscribe to property changes
            PropertyChanged += (s, e) =>
            {
                switch (e.PropertyName)
                {
                    case nameof(IsScheduleEnabled):
                        ThemeService.SaveIsScheduleEnabled(IsScheduleEnabled);
                        break;
                    case nameof(DarkModeStartTime):
                        ThemeService.SaveDarkModeStartTime(DarkModeStartTime);
                        break;
                    case nameof(DarkModeEndTime):
                        ThemeService.SaveDarkModeEndTime(DarkModeEndTime);
                        break;
                }
            };
        }

        [RelayCommand]
        private void ChangeTheme(AppTheme newTheme)
        {
            if (SelectedTheme != newTheme)
            {
                SelectedTheme = newTheme;
                ThemeService.SaveTheme(newTheme);

                ThemeService.SetApplicationTheme(newTheme);

                System.Diagnostics.Debug.WriteLine($"Theme changed to {newTheme}. A restart might be required for full effect.");
            }
        }

        public ApplicationTheme CurrentApplicationTheme
        {
            get => (App.Current as App)?.RequestedTheme ?? ApplicationTheme.Light;
        }
    }
}
