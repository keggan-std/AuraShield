#nullable enable
using AuraShield.Models;
using AuraShield.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.ServiceProcess;
using System.Threading.Tasks;

namespace AuraShield.ViewModels
{
    public partial class FirewallViewModel : ObservableObject
    {
        private static FirewallViewModel? _instance;
        public static FirewallViewModel Instance => _instance ??= new FirewallViewModel();

        private readonly ServiceMonitorService _serviceMonitorService;
        private readonly FirewallService _firewallService;
        private readonly ServiceCacheService _cacheService;

        private List<ServiceInfo> _allServices = new();
        private bool _hasLoadedOnce;
        private bool _isRebuilding;

        [ObservableProperty]
        public partial ObservableCollection<object> AllowedDisplayItems { get; set; }

        [ObservableProperty]
        public partial ObservableCollection<object> BlockedDisplayItems { get; set; }

        [ObservableProperty]
        public partial bool IsLoading { get; set; }

        [ObservableProperty]
        public partial string SearchText { get; set; }

        [ObservableProperty]
        public partial int SelectedStatusFilterIndex { get; set; }

        private FirewallViewModel()
        {
            _serviceMonitorService = new ServiceMonitorService();
            _firewallService = new FirewallService();
            _cacheService = new ServiceCacheService();
            AllowedDisplayItems = new ObservableCollection<object>();
            BlockedDisplayItems = new ObservableCollection<object>();
            SearchText = string.Empty;
            SelectedStatusFilterIndex = 0;
        }

        partial void OnSearchTextChanged(string value)
        {
            RebuildDisplayItems();
        }

        partial void OnSelectedStatusFilterIndexChanged(int value)
        {
            RebuildDisplayItems();
        }

        /// <summary>
        /// Called when the page is navigated to. Full load on first visit,
        /// quick firewall-state refresh on subsequent visits.
        /// </summary>
        public async Task EnsureLoadedAsync()
        {
            if (!_hasLoadedOnce)
            {
                await LoadServicesAsync();
            }
            else
            {
                await RefreshBlockedStatesAsync();
            }
        }

        [RelayCommand]
        private async Task LoadServicesAsync()
        {
            IsLoading = true;
            try
            {
                if (_cacheService.CacheExists())
                {
                    var cached = await _cacheService.LoadCacheAsync();
                    _allServices = cached.Select(c => new ServiceInfo
                    {
                        ServiceName = c.ServiceName,
                        DisplayName = c.DisplayName,
                        ExecutablePath = c.ExecutablePath,
                        StartMode = c.StartMode,
                        Description = c.Description,
                        CompanyName = c.CompanyName,
                        ImagePath = c.ImagePath,
                        Status = Enum.TryParse<ServiceControllerStatus>(c.Status, out var s) ? s : ServiceControllerStatus.Stopped,
                        Importance = Enum.TryParse<ServiceImportance>(c.Importance, out var imp) ? imp : ServiceImportanceService.Classify(c.ServiceName)
                    }).ToList();
                }
                else
                {
                    await RefreshFromWmiAsync();
                    return; // RefreshFromWmiAsync sets _hasLoadedOnce
                }

                // Batch check: scan all firewall rules once
                await ApplyBlockedStatesAsync();
                RebuildDisplayItems();
                _hasLoadedOnce = true;
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// Quick refresh: batch-checks firewall blocked states on background thread.
        /// </summary>
        private async Task RefreshBlockedStatesAsync()
        {
            await ApplyBlockedStatesAsync();
            RebuildDisplayItems();
        }

        /// <summary>
        /// Scans all firewall rules once on a background thread and applies blocked states.
        /// O(rules + services) instead of O(rules * services).
        /// </summary>
        private async Task ApplyBlockedStatesAsync()
        {
            var blockedNames = await Task.Run(() => _firewallService.GetAllBlockedServiceNames());
            foreach (var service in _allServices)
            {
                service.IsBlocked = blockedNames.Contains(service.ServiceName);
            }
        }

        [RelayCommand]
        private async Task RefreshServicesAsync()
        {
            IsLoading = true;
            try
            {
                await RefreshFromWmiAsync();
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task RefreshFromWmiAsync()
        {
            var serviceList = await _serviceMonitorService.GetServiceInformationAsync();
            _allServices = serviceList;

            // Save to cache
            var cacheEntries = _allServices.Select(s => new ServiceCacheEntry
            {
                ServiceName = s.ServiceName,
                DisplayName = s.DisplayName,
                ExecutablePath = s.ExecutablePath,
                StartMode = s.StartMode,
                Description = s.Description,
                CompanyName = s.CompanyName,
                ImagePath = s.ImagePath,
                Status = s.Status.ToString(),
                Importance = s.Importance.ToString()
            }).ToList();
            await _cacheService.SaveCacheAsync(cacheEntries);

            await ApplyBlockedStatesAsync();
            RebuildDisplayItems();
            _hasLoadedOnce = true;
        }

        /// <summary>
        /// Indicates a rebuild is in progress, used to suppress spurious toggle events.
        /// </summary>
        public bool IsRebuilding => _isRebuilding;

        private void RebuildDisplayItems()
        {
            _isRebuilding = true;
            try
            {
                var filtered = _allServices.AsEnumerable();

                if (!string.IsNullOrWhiteSpace(SearchText))
                {
                    string search = SearchText.Trim();
                    filtered = filtered.Where(s =>
                        s.DisplayName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        s.ServiceName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        s.CompanyName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        s.Description.Contains(search, StringComparison.OrdinalIgnoreCase));
                }

                filtered = SelectedStatusFilterIndex switch
                {
                    1 => filtered.Where(s => s.Status == ServiceControllerStatus.Running),
                    2 => filtered.Where(s => s.Status == ServiceControllerStatus.Stopped),
                    3 => filtered.Where(s => s.StartMode.Equals("Auto", StringComparison.OrdinalIgnoreCase)),
                    _ => filtered
                };

                var servicesList = filtered.OrderBy(s => s.DisplayName).ToList();

                var groups = new Dictionary<string, List<ServiceInfo>>(StringComparer.OrdinalIgnoreCase);
                var ungrouped = new List<ServiceInfo>();

                foreach (var svc in servicesList)
                {
                    string exe = svc.ExecutablePath;
                    bool isSvchost = exe.Contains("svchost.exe", StringComparison.OrdinalIgnoreCase) ||
                                     string.IsNullOrEmpty(exe);

                    if (isSvchost)
                    {
                        ungrouped.Add(svc);
                    }
                    else
                    {
                        if (!groups.ContainsKey(exe))
                            groups[exe] = new List<ServiceInfo>();
                        groups[exe].Add(svc);
                    }
                }

                var allowedItems = new List<object>();
                var blockedItems = new List<object>();

                foreach (var kvp in groups.OrderBy(g => g.Key))
                {
                    if (kvp.Value.Count == 1)
                    {
                        var svc = kvp.Value[0];
                        if (svc.IsBlocked) blockedItems.Add(svc);
                        else allowedItems.Add(svc);
                    }
                    else
                    {
                        var group = new ServiceGroupInfo
                        {
                            ExecutablePath = kvp.Key,
                            GroupDisplayName = System.IO.Path.GetFileNameWithoutExtension(kvp.Key),
                            CompanyName = kvp.Value.FirstOrDefault(s => !string.IsNullOrEmpty(s.CompanyName))?.CompanyName ?? string.Empty,
                            Description = $"{kvp.Value.Count} services",
                            IsExpanded = false
                        };

                        foreach (var child in kvp.Value)
                        {
                            child.IsChildOfGroup = true;
                            group.Children.Add(child);
                        }
                        group.UpdateBlockedState();

                        if (group.IsBlocked) blockedItems.Add(group);
                        else allowedItems.Add(group);
                    }
                }

                foreach (var svc in ungrouped)
                {
                    if (svc.IsBlocked) blockedItems.Add(svc);
                    else allowedItems.Add(svc);
                }

                AllowedDisplayItems = new ObservableCollection<object>(allowedItems);
                BlockedDisplayItems = new ObservableCollection<object>(blockedItems);
            }
            finally
            {
                _isRebuilding = false;
            }
        }

        [RelayCommand]
        private async Task ToggleServiceBlockAsync(ServiceInfo? service)
        {
            if (service == null || string.IsNullOrEmpty(service.ServiceName)) return;

            bool wasBlocked = service.IsBlocked;
            await Task.Run(() =>
            {
                if (wasBlocked)
                {
                    _firewallService.RemoveAllServiceRules(service.ServiceName);
                }
                else
                {
                    _firewallService.AddOrUpdateServiceRule(service.ServiceName, false, 1);
                    _firewallService.AddOrUpdateServiceRule(service.ServiceName, false, 2);
                }
            });

            service.IsBlocked = !wasBlocked;
            RebuildDisplayItems();
        }

        [RelayCommand]
        private async Task ToggleGroupBlockAsync(ServiceGroupInfo? group)
        {
            if (group == null) return;

            bool shouldBlock = !group.IsBlocked;
            var children = group.Children.ToList();

            await Task.Run(() =>
            {
                foreach (var child in children)
                {
                    if (shouldBlock && !child.IsBlocked)
                    {
                        _firewallService.AddOrUpdateServiceRule(child.ServiceName, false, 1);
                        _firewallService.AddOrUpdateServiceRule(child.ServiceName, false, 2);
                    }
                    else if (!shouldBlock && child.IsBlocked)
                    {
                        _firewallService.RemoveAllServiceRules(child.ServiceName);
                    }
                }
            });

            foreach (var child in children)
            {
                child.IsBlocked = shouldBlock;
            }

            group.UpdateBlockedState();
            RebuildDisplayItems();
        }

        public int GetBlockedServiceCount()
        {
            return _allServices.Count(s => s.IsBlocked);
        }
    }
}
