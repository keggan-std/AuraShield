using AuraShield.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AuraShield.Views
{
    public sealed partial class HomePage : Page
    {
        public HomePage()
        {
            this.InitializeComponent();
            this.Loaded += HomePage_Loaded;
        }

        private void HomePage_Loaded(object sender, RoutedEventArgs e)
        {
            // Show current theme
            var savedTheme = ThemeService.GetSavedTheme();
            ThemeStatusText.Text = savedTheme switch
            {
                AppTheme.Light => "Light",
                AppTheme.Dark => "Dark",
                _ => "System Default"
            };

            // Count blocked services (via COM firewall check)
            try
            {
                var firewallService = new FirewallService();
                System.Type policyType = System.Type.GetTypeFromProgID("HNetCfg.FwPolicy2");
                dynamic firewallPolicy = System.Activator.CreateInstance(policyType);
                int blockedCount = 0;
                foreach (dynamic rule in firewallPolicy.Rules)
                {
                    if (((string)rule.Name).StartsWith("AuraShield_") &&
                        ((int)rule.Action) == 0 &&
                        ((bool)rule.Enabled))
                    {
                        blockedCount++;
                    }
                }
                // Each service has 2 rules (In + Out), so divide by 2 for service count
                int serviceCount = blockedCount / 2;
                BlockedCountText.Text = serviceCount == 1 ? "1 service" : $"{serviceCount} services";
                ProtectionStatusText.Text = serviceCount > 0 ? "Active" : "No rules set";
            }
            catch
            {
                BlockedCountText.Text = "Unknown";
                ProtectionStatusText.Text = "Check permissions";
            }
        }

        private void NavigateFirewall_Click(object sender, RoutedEventArgs e)
        {
            // Navigate via the parent MainPage's NavigationView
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

        private void NavigateSettings_Click(object sender, RoutedEventArgs e)
        {
            if (this.Frame?.Parent is NavigationView navView)
            {
                navView.SelectedItem = navView.SettingsItem;
            }
        }
    }
}
