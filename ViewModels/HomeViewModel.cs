#nullable enable
using AuraShield.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Threading.Tasks;

namespace AuraShield.ViewModels
{
    public partial class HomeViewModel : ObservableObject
    {
        private readonly FirewallService _firewallService = new();

        [ObservableProperty]
        public partial string ProtectionStatus { get; set; }

        [ObservableProperty]
        public partial string BlockedCountText { get; set; }

        [ObservableProperty]
        public partial string ThemeStatusText { get; set; }

        public HomeViewModel()
        {
            ProtectionStatus = "Checking...";
            BlockedCountText = "...";
            ThemeStatusText = "...";
        }

        public async Task RefreshAsync()
        {
            // Theme status (lightweight, just reads settings file)
            var savedTheme = ThemeService.GetSavedTheme();
            ThemeStatusText = savedTheme switch
            {
                AppTheme.Light => "Light",
                AppTheme.Dark => "Dark",
                _ => "System Default"
            };

            if (ThemeService.GetIsScheduleEnabled())
            {
                string mode = ThemeService.GetScheduleMode();
                ThemeStatusText += mode == "SunriseSunset" ? " (Auto: Sun)" : " (Scheduled)";
            }

            // Count blocked services on background thread using batch scan
            int serviceCount = await Task.Run(() => _firewallService.GetBlockedServiceCount());
            BlockedCountText = serviceCount == 1 ? "1 service" : $"{serviceCount} services";
            ProtectionStatus = serviceCount > 0 ? "Active" : "No rules set";
        }
    }
}
