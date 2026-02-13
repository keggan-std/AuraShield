#nullable enable
using AuraShield.Models;
using AuraShield.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using WindowsFirewallHelper;

namespace AuraShield.ViewModels
{
    public partial class FirewallViewModel : ObservableObject
    {
        private readonly ServiceMonitorService _serviceMonitorService;
        private readonly FirewallService _firewallService;

        [ObservableProperty]
        public partial ObservableCollection<ServiceInfo> Services { get; set; }

        [ObservableProperty]
        public partial bool IsLoading { get; set; }

        public FirewallViewModel()
        {
            _serviceMonitorService = new ServiceMonitorService();
            _firewallService = new FirewallService();
            Services = new ObservableCollection<ServiceInfo>();

            LoadServicesCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadServicesAsync()
        {
            IsLoading = true;
            Services.Clear();
            var serviceList = await _serviceMonitorService.GetServiceInformationAsync();
            foreach (var service in serviceList)
            {
                service.IsBlocked = _firewallService.IsServiceBlocked(service.ServiceName);
                Services.Add(service);
            }
            IsLoading = false;
        }

        [RelayCommand]
        private void BlockService(ServiceInfo service)
        {
            if (service == null || string.IsNullOrEmpty(service.ServiceName)) return;

            bool blockedInbound = _firewallService.AddOrUpdateServiceRule(service.ServiceName, false, 1);
            bool blockedOutbound = _firewallService.AddOrUpdateServiceRule(service.ServiceName, false, 2);

            if (blockedInbound || blockedOutbound)
            {
                service.IsBlocked = true;
                OnPropertyChanged(nameof(Services));
            }
        }

        [RelayCommand]
        private void UnblockService(ServiceInfo service)
        {
            if (service == null || string.IsNullOrEmpty(service.ServiceName)) return;

            _firewallService.RemoveServiceRule($"AuraShield_Service_{service.ServiceName}");
            service.IsBlocked = false;
            OnPropertyChanged(nameof(Services));
        }
    }
}
