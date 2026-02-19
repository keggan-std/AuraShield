#nullable enable
using AuraShield.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.ServiceProcess;
using System.Threading.Tasks;

namespace AuraShield.Services
{
    public class ServiceMonitorService
    {
        public async Task<List<ServiceInfo>> GetServiceInformationAsync()
        {
            return await Task.Run(GetServiceInformation);
        }

        private static List<ServiceInfo> GetServiceInformation()
        {
            var serviceList = new List<ServiceInfo>();
            var companyCache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            try
            {
                string query = "SELECT Name, DisplayName, ProcessId, State, StartMode, Description, PathName FROM Win32_Service";
                using var searcher = new ManagementObjectSearcher(query);
                foreach (ManagementObject mo in searcher.Get())
                {
                    using (mo) // Dispose each ManagementObject
                    {
                        string serviceName = mo["Name"]?.ToString() ?? string.Empty;
                        string displayName = mo["DisplayName"]?.ToString() ?? string.Empty;
                        uint processId = mo["ProcessId"] != null ? (uint)mo["ProcessId"] : 0;
                        string state = mo["State"]?.ToString() ?? "Unknown";
                        string startMode = mo["StartMode"]?.ToString() ?? string.Empty;
                        string description = mo["Description"]?.ToString() ?? string.Empty;
                        string pathName = mo["PathName"]?.ToString() ?? string.Empty;

                        string exePath = ParseExecutablePath(pathName);

                        // Cache FileVersionInfo by exe path to avoid repeated disk I/O
                        string companyName = string.Empty;
                        if (!string.IsNullOrEmpty(exePath))
                        {
                            if (companyCache.TryGetValue(exePath, out string? cached))
                            {
                                companyName = cached;
                            }
                            else if (File.Exists(exePath))
                            {
                                try
                                {
                                    var versionInfo = FileVersionInfo.GetVersionInfo(exePath);
                                    companyName = versionInfo.CompanyName ?? string.Empty;
                                }
                                catch { }
                                companyCache[exePath] = companyName;
                            }
                        }

                        ServiceControllerStatus status = state switch
                        {
                            "Running" => ServiceControllerStatus.Running,
                            "Stopped" => ServiceControllerStatus.Stopped,
                            "Paused" => ServiceControllerStatus.Paused,
                            "Start Pending" => ServiceControllerStatus.StartPending,
                            "Stop Pending" => ServiceControllerStatus.StopPending,
                            "Continue Pending" => ServiceControllerStatus.ContinuePending,
                            "Pause Pending" => ServiceControllerStatus.PausePending,
                            _ => ServiceControllerStatus.Stopped
                        };

                        serviceList.Add(new ServiceInfo
                        {
                            ServiceName = serviceName,
                            DisplayName = displayName,
                            Status = status,
                            ProcessId = (int)processId,
                            ExecutablePath = exePath,
                            StartMode = startMode,
                            Description = description,
                            CompanyName = companyName,
                            ImagePath = pathName,
                            Importance = ServiceImportanceService.Classify(serviceName)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error querying services via WMI: {ex.Message}");
            }

            return serviceList;
        }

        private static string ParseExecutablePath(string pathName)
        {
            if (string.IsNullOrWhiteSpace(pathName)) return string.Empty;

            if (pathName.StartsWith('"'))
            {
                int endQuote = pathName.IndexOf('"', 1);
                if (endQuote > 1)
                {
                    return pathName.Substring(1, endQuote - 1);
                }
            }

            int exeIndex = pathName.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
            if (exeIndex > 0)
            {
                return pathName[..(exeIndex + 4)];
            }

            return pathName.Trim();
        }
    }
}
