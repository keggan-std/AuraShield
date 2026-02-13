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
        public AppTheme SelectedTheme { get; set; }

        [ObservableProperty]
        public bool IsScheduleEnabled { get; set; }

        [ObservableProperty]
        public TimeSpan DarkModeStartTime { get; set; }

        [ObservableProperty]
        public TimeSpan DarkModeEndTime { get; set; }

        public SettingsViewModel()
        {
            // Load the initial theme settings
            SelectedTheme = ThemeService.GetSavedTheme();
            IsScheduleEnabled = ThemeService.GetIsScheduleEnabled();
            DarkModeStartTime = ThemeService.GetDarkModeStartTime();
            DarkModeEndTime = ThemeService.GetDarkModeEndTime();
        }

        [RelayCommand]
        private void ChangeTheme(AppTheme newTheme)
        {
            if (SelectedTheme != newTheme)
            {
                SelectedTheme = newTheme;
                ThemeService.SaveTheme(newTheme);

                // For a full theme change, the app usually needs to be restarted.
                // However, we can immediately update the application's RequestedTheme for a partial change.
                ThemeService.SetApplicationTheme(newTheme);

                // Optionally, inform the user that a restart might be needed.
                // In a real app, you might show a dialog here.
                System.Diagnostics.Debug.WriteLine($"Theme changed to {newTheme}. A restart might be required for full effect.");
            }
        }

        [RelayCommand]
        private void SaveScheduleSettings()
        {
            ThemeService.SaveIsScheduleEnabled(IsScheduleEnabled);
            ThemeService.SaveDarkModeStartTime(DarkModeStartTime);
            ThemeService.SaveDarkModeEndTime(DarkModeEndTime);
        }


        // Helper property for the UI to bind to the current application theme
        public ApplicationTheme CurrentApplicationTheme
        {
            get => (App.Current as App)?.RequestedTheme ?? ApplicationTheme.Light;
        }
    }
}
