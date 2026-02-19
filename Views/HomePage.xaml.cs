#nullable enable
using AuraShield.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AuraShield.Views
{
    public sealed partial class HomePage : Page
    {
        public HomeViewModel ViewModel { get; }

        public HomePage()
        {
            this.InitializeComponent();
            ViewModel = new HomeViewModel();
            this.DataContext = ViewModel;
            this.Loaded += HomePage_Loaded;
        }

        private async void HomePage_Loaded(object sender, RoutedEventArgs e)
        {
            await ViewModel.RefreshAsync();
        }

        private void ProtectionCard_Click(object sender, RoutedEventArgs e) => NavigateToFirewall();
        private void BlockedCard_Click(object sender, RoutedEventArgs e) => NavigateToFirewall();
        private void ThemeCard_Click(object sender, RoutedEventArgs e) => NavigateToSettings();
        private void NavigateFirewall_Click(object sender, RoutedEventArgs e) => NavigateToFirewall();
        private void NavigateSettings_Click(object sender, RoutedEventArgs e) => NavigateToSettings();

        private void NavigateToFirewall()
        {
            if (this.Frame?.Parent is NavigationView navView)
            {
                foreach (var item in navView.MenuItems)
                {
                    if (item is NavigationViewItem navItem && navItem.Tag as string == "FirewallPage")
                    {
                        navView.SelectedItem = navItem;
                        return;
                    }
                }
            }
        }

        private void NavigateToSettings()
        {
            if (this.Frame?.Parent is NavigationView navView)
            {
                navView.SelectedItem = navView.SettingsItem;
            }
        }
    }
}
