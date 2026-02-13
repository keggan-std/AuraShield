using AuraShield.Models;
using AuraShield.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WindowsFirewallHelper; // For FirewallDirection

namespace AuraShield.Views
{
    public sealed partial class FirewallPage : Page
    {
        public FirewallViewModel ViewModel { get; }

        public FirewallPage()
        {
            this.InitializeComponent();
            ViewModel = new FirewallViewModel();
            this.DataContext = ViewModel;
        }

        private void ServiceBlockingToggle_Toggled(object sender, RoutedEventArgs e)
        {
            ToggleSwitch toggleSwitch = sender as ToggleSwitch;
            if (toggleSwitch != null)
            {
                ServiceInfo service = toggleSwitch.DataContext as ServiceInfo;
                if (service != null)
                {
                    if (toggleSwitch.IsOn)
                    {
                        // Block the service (Outbound and Inbound)
                        ViewModel.BlockServiceCommand.Execute(service);
                    }
                    else
                    {
                        // Unblock the service
                        ViewModel.UnblockServiceCommand.Execute(service);
                    }
                }
            }
        }
    }
}
