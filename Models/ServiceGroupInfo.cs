#nullable enable
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AuraShield.Models
{
    public partial class ServiceGroupInfo : ObservableObject
    {
        public string ExecutablePath { get; set; }
        public string GroupDisplayName { get; set; }
        public string CompanyName { get; set; }
        public string Description { get; set; }

        [ObservableProperty]
        public partial bool IsExpanded { get; set; }

        [ObservableProperty]
        public partial bool IsBlocked { get; set; }

        public ObservableCollection<ServiceInfo> Children { get; set; }

        public ServiceGroupInfo()
        {
            ExecutablePath = string.Empty;
            GroupDisplayName = string.Empty;
            CompanyName = string.Empty;
            Description = string.Empty;
            Children = new ObservableCollection<ServiceInfo>();
        }

        public void UpdateBlockedState()
        {
            if (Children.Count == 0) return;
            bool allBlocked = true;
            foreach (var child in Children)
            {
                if (!child.IsBlocked)
                {
                    allBlocked = false;
                    break;
                }
            }
            IsBlocked = allBlocked;
        }
    }
}
