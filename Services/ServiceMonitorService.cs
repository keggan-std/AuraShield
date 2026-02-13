using AuraShield.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Management; // For WMI
using System.ServiceProcess;
using System.Threading.Tasks;

namespace AuraShield.Services
{
    public class ServiceMonitorService
    {
        /// <summary>
        /// Retrieves a list of all installed Windows services with their process and parent process information.
        /// </summary>
        /// <returns>A list of ServiceInfo objects.</returns>
        public async Task<List<ServiceInfo>> GetServiceInformationAsync()
        {
            return await Task.Run(() => GetServiceInformation());
        }

        private List<ServiceInfo> GetServiceInformation()
        {
            List<ServiceInfo> serviceList = new List<ServiceInfo>();

            // Get all services installed on the computer
            ServiceController[] services = ServiceController.GetServices();

            foreach (ServiceController service in services)
            {
                ServiceInfo currentServiceInfo = new ServiceInfo
                {
                    ServiceName = service.ServiceName,
                    DisplayName = service.DisplayName,
                    Status = service.Status
                };

                try
                {
                    // Use WMI to get the Process ID (PID) for the service
                    string query = $"SELECT ProcessId FROM Win32_Service WHERE Name = '{service.ServiceName}'";
                    using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(query))
                    {
                        foreach (ManagementObject managementObject in searcher.Get())
                        {
                            uint processId = (uint)managementObject["ProcessId"];

                            if (processId > 0)
                            {
                                try
                                {
                                    Process process = Process.GetProcessById((int)processId);
                                    currentServiceInfo.ProcessId = process.Id;
                                    currentServiceInfo.ProcessName = process.ProcessName;
                                    currentServiceInfo.ExecutablePath = process.MainModule?.FileName ?? "N/A";

                                    // Attempt to find the parent process
                                    currentServiceInfo.ParentProcessId = GetParentProcessId(process);
                                    if (currentServiceInfo.ParentProcessId > 0)
                                    {
                                        try
                                        {
                                            Process parentProcess = Process.GetProcessById(currentServiceInfo.ParentProcessId);
                                            currentServiceInfo.ParentProcessName = parentProcess.ProcessName;
                                        }
                                        catch (ArgumentException) { /* Parent process might have exited */ }
                                        catch (InvalidOperationException) { /* Access denied to parent process */ }
                                    }
                                }
                                catch (ArgumentException)
                                {
                                    // Process might have terminated between WMI query and GetProcessById
                                    currentServiceInfo.ProcessId = 0;
                                    currentServiceInfo.ProcessName = "Terminated";
                                }
                                catch (InvalidOperationException)
                                {
                                    // Access denied to process information
                                    currentServiceInfo.ProcessName = "Access Denied";
                                }
                            }
                            break; // Only need the first ProcessId if multiple are returned (unlikely for service)
                        }
                    }
                }
                catch (ManagementException ex)
                {
                    // WMI error (e.g., service not found by WMI, or permissions)
                    currentServiceInfo.ProcessName = $"WMI Error: {ex.Message}";
                }
                catch (Exception ex)
                {
                    // General unexpected error
                    currentServiceInfo.ProcessName = $"Error: {ex.Message}";
                }

                serviceList.Add(currentServiceInfo);
            }

            return serviceList;
        }

        /// <summary>
        /// Gets the parent process ID of a given process.
        /// </summary>
        /// <param name="process">The process to find the parent of.</param>
        /// <returns>The parent process ID, or 0 if not found.</returns>
        private int GetParentProcessId(Process process)
        {
            try
            {
                using (ManagementObject mo = new ManagementObject($"win32_process.Handle='{process.Id}'"))
                {
                    mo.Get();
                    return Convert.ToInt32(mo["ParentProcessId"]);
                }
            }
            catch (Exception)
            {
                return 0;
            }
        }
    }
}
