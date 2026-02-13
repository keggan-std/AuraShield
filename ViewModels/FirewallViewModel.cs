using AuraShield.Models;
using AuraShield.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using WindowsFirewallHelper; // For FirewallDirection

namespace AuraShield.ViewModels
{
    public partial class FirewallViewModel : ObservableObject
    {
        private readonly ServiceMonitorService _serviceMonitorService;
        private readonly FirewallService _firewallService;

        [ObservableProperty]
        public ObservableCollection<ServiceInfo> Services { get; set; }

        [ObservableProperty]
        public bool IsLoading { get; set; }

        public FirewallViewModel()
        {
            _serviceMonitorService = new ServiceMonitorService();
            _firewallService = new FirewallService();
            Services = new ObservableCollection<ServiceInfo>(); // Initialize the public property

            LoadServicesCommand.Execute(null); // Load services on startup
        }

        [RelayCommand]
        private async Task LoadServicesAsync()
        {
            IsLoading = true;
            Services.Clear();
            var serviceList = await _serviceMonitorService.GetServiceInformationAsync();
            foreach (var service in serviceList)
            {
                // Check firewall status for each service
                // Note: IsServiceBlocked only checks for rules created by AuraShield.
                // For a more comprehensive check, you might need to enumerate all rules.
                service.IsBlocked = _firewallService.IsServiceBlocked(service.ServiceName);
                Services.Add(service);
            }
            IsLoading = false;
        }

        [RelayCommand]
        private void BlockService(ServiceInfo service)
        {
            if (service == null || string.IsNullOrEmpty(service.ServiceName)) return;

            // Block both inbound and outbound traffic
            // 1 = Inbound direction, 2 = Outbound direction
            bool blockedInbound = _firewallService.AddOrUpdateServiceRule(service.ServiceName, false, 1);
            bool blockedOutbound = _firewallService.AddOrUpdateServiceRule(service.ServiceName, false, 2);

            if (blockedInbound || blockedOutbound)
            {
                service.IsBlocked = true;
                // Optionally, refresh UI for this service
                OnPropertyChanged(nameof(Services)); // Notify collection changed
            }
        }

        [RelayCommand]
        private void UnblockService(ServiceInfo service)
        {
            if (service == null || string.IsNullOrEmpty(service.ServiceName)) return;

            // To unblock, we need to know the rule names. For simplicity here, we assume a single rule.
            // A more robust solution would track rule names associated with services.
            // For now, we'll try to remove any existing rules with the ServiceName
            // Note: This needs to be improved as rule names are GUID based.
            // For now, it will remove any existing AuraShield rules.
            _firewallService.RemoveServiceRule($"AuraShield_Service_{service.ServiceName}"); // Placeholder, actual rule name will be complex
            service.IsBlocked = false;
            OnPropertyChanged(nameof(Services));
        }

        // Add similar commands for blocking/unblocking applications (based on ExecutablePath from ServiceInfo)
        // Global block/unblock for all services will require iterating through Services collection and applying rules.
    }
}
