using System;
using System.Diagnostics;
using System.ServiceProcess;
using CommunityToolkit.Mvvm.ComponentModel; // For ObservableObject and ObservableProperty

namespace AuraShield.Models
{
    // Make ServiceInfo an ObservableObject if its properties need to notify UI on change
    // without refreshing the entire collection. This is good practice for items in a list.
    public partial class ServiceInfo : ObservableObject
    {
        public string ServiceName { get; set; }
        public string DisplayName { get; set; }
        public ServiceControllerStatus Status { get; set; }
        public int ProcessId { get; set; }
        public string ProcessName { get; set; }
        public string ExecutablePath { get; set; }
        public int ParentProcessId { get; set; }
        public string ParentProcessName { get; set; }

        [ObservableProperty]
        public bool IsBlocked { get; set; } // New property for firewall status

        public ServiceInfo()
        {
            ServiceName = string.Empty;
            DisplayName = string.Empty;
            ProcessName = string.Empty;
            ExecutablePath = string.Empty;
            ParentProcessName = string.Empty;
            // IsBlocked is now a public partial property, default will be false
        }

        public override string ToString()
        {
            return $"Service: {DisplayName} ({ServiceName}), Status: {Status}, PID: {ProcessId}, Process: {ProcessName}, Path: {ExecutablePath}, Parent PID: {ParentProcessId}, Parent: {ParentProcessName}, Blocked: {IsBlocked}";
        }
    }
}
