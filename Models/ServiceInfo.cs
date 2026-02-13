#nullable enable
using System;
using System.Diagnostics;
using System.ServiceProcess;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AuraShield.Models
{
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
        public partial bool IsBlocked { get; set; }

        public ServiceInfo()
        {
            ServiceName = string.Empty;
            DisplayName = string.Empty;
            ProcessName = string.Empty;
            ExecutablePath = string.Empty;
            ParentProcessName = string.Empty;
        }

        public override string ToString()
        {
            return $"Service: {DisplayName} ({ServiceName}), Status: {Status}, PID: {ProcessId}, Process: {ProcessName}, Path: {ExecutablePath}, Parent PID: {ParentProcessId}, Parent: {ParentProcessName}, Blocked: {IsBlocked}";
        }
    }
}
