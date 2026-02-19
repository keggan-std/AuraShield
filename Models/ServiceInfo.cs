#nullable enable
using System.ServiceProcess;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AuraShield.Models
{
    public enum ServiceImportance
    {
        Unknown,
        NeedsInternet,
        Critical
    }

    public partial class ServiceInfo : ObservableObject
    {
        public string ServiceName { get; set; }
        public string DisplayName { get; set; }
        public ServiceControllerStatus Status { get; set; }
        public int ProcessId { get; set; }
        public string ExecutablePath { get; set; }
        public string StartMode { get; set; }
        public string Description { get; set; }
        public string CompanyName { get; set; }
        public string ImagePath { get; set; }
        public bool IsChildOfGroup { get; set; }
        public ServiceImportance Importance { get; set; }

        [ObservableProperty]
        public partial bool IsBlocked { get; set; }

        public ServiceInfo()
        {
            ServiceName = string.Empty;
            DisplayName = string.Empty;
            ExecutablePath = string.Empty;
            StartMode = string.Empty;
            Description = string.Empty;
            CompanyName = string.Empty;
            ImagePath = string.Empty;
            Importance = ServiceImportance.Unknown;
        }
    }
}
