using AuraShield.Services;
using AuraShield.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace AuraShield.Views
{
    public sealed partial class SettingsPage : Page
    {
        public SettingsViewModel ViewModel { get; }

        public SettingsPage()
        {
            this.InitializeComponent();
            ViewModel = new SettingsViewModel();
            this.DataContext = ViewModel;

            // Set initial radio button selection to match saved theme
            ThemeRadioButtons.SelectedIndex = (int)ViewModel.SelectedTheme;
        }

        private void ThemeRadioButtons_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ThemeRadioButtons.SelectedIndex >= 0)
            {
                var newTheme = (AppTheme)ThemeRadioButtons.SelectedIndex;
                ViewModel.ChangeThemeCommand.Execute(newTheme);
            }
        }
    }
}
