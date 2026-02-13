using AuraShield.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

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
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            // Optionally refresh theme selection in UI if system theme changed
            // This might involve calling a method on the ViewModel to re-evaluate SelectedTheme
            // or simply relying on the TwoWay binding if a property in ViewModel is ObservableProperty.
        }
    }
}
