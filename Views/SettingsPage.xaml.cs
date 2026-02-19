#nullable enable
using AuraShield.Services;
using AuraShield.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AuraShield.Views
{
    public sealed partial class SettingsPage : Page
    {
        public SettingsViewModel ViewModel { get; }
        private bool _isInitializing = true;

        public SettingsPage()
        {
            this.InitializeComponent();
            ViewModel = new SettingsViewModel();
            this.DataContext = ViewModel;

            // Set initial selections without triggering handlers
            ThemeRadioButtons.SelectedIndex = (int)ViewModel.SelectedTheme;
            ScheduleModeRadio.SelectedIndex = ViewModel.ThemeScheduleMode == "SunriseSunset" ? 1 : 0;
            UpdateScheduleModeVisibility();

            _isInitializing = false;
        }

        private void ThemeRadioButtons_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isInitializing) return;
            if (ThemeRadioButtons.SelectedIndex >= 0)
            {
                var newTheme = (AppTheme)ThemeRadioButtons.SelectedIndex;
                ViewModel.ChangeThemeCommand.Execute(newTheme);
            }
        }

        private void ScheduleMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isInitializing) return;
            ViewModel.ThemeScheduleMode = ScheduleModeRadio.SelectedIndex == 1
                ? "SunriseSunset"
                : "Manual";
            UpdateScheduleModeVisibility();
        }

        private void UpdateScheduleModeVisibility()
        {
            bool isSunrise = ViewModel.ThemeScheduleMode == "SunriseSunset";
            ManualTimesPanel.Visibility = isSunrise ? Visibility.Collapsed : Visibility.Visible;
            LocationCard.Visibility = isSunrise ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
