#nullable enable
using AuraShield.Models;
using System;
using System.Collections.Generic;

namespace AuraShield.Services
{
    /// <summary>
    /// Classifies Windows services by their internet dependency and criticality.
    /// </summary>
    public static class ServiceImportanceService
    {
        // Critical services: blocking these will break Windows, networking, or core functionality.
        // DO NOT block unless you know exactly what you're doing.
        private static readonly HashSet<string> CriticalServices = new(StringComparer.OrdinalIgnoreCase)
        {
            // Core networking - without these, Windows loses all network connectivity
            "Dhcp",           // DHCP Client - IP address assignment
            "Dnscache",       // DNS Client - domain name resolution
            "NlaSvc",         // Network Location Awareness
            "nsi",            // Network Store Interface Service
            "Netman",         // Network Connections
            "LanmanWorkstation", // Workstation (SMB client)
            "LanmanServer",   // Server (SMB server)
            "BFE",            // Base Filtering Engine (WFP foundation)
            "mpssvc",         // Windows Defender Firewall
            "WinHttpAutoProxySvc", // WinHTTP Web Proxy Auto-Discovery

            // Windows Update & Security - needed for OS updates and security
            "wuauserv",       // Windows Update
            "WaaSMedicSvc",   // Windows Update Medic Service
            "UsoSvc",         // Update Orchestrator Service
            "SecurityHealthService", // Windows Security Center
            "WinDefend",      // Microsoft Defender Antivirus
            "WdNisSvc",       // Microsoft Defender Network Inspection
            "wscsvc",         // Security Center

            // Core Windows services
            "RpcSs",          // Remote Procedure Call
            "RpcEptMapper",   // RPC Endpoint Mapper
            "DcomLaunch",     // DCOM Server Process Launcher
            "LSM",            // Local Session Manager
            "Schedule",       // Task Scheduler
            "ProfSvc",        // User Profile Service
            "EventLog",       // Windows Event Log
            "Power",          // Power service
            "PlugPlay",       // Plug and Play
            "SystemEventsBroker", // System Events Broker

            // Authentication & Credentials
            "SamSs",          // Security Accounts Manager
            "VaultSvc",       // Credential Manager
            "lsass",          // Local Security Authority (not a service name but included for completeness)
            "Netlogon",       // Netlogon (domain environments)
            "CryptSvc",       // Cryptographic Services

            // Storage & File System
            "StorSvc",        // Storage Service
            "IKEEXT",         // IKE and AuthIP IPsec Keying Modules
            "PolicyAgent",    // IPsec Policy Agent
        };

        // Services that need internet to function properly.
        // Safe to block if you don't use the feature, but the feature won't work without internet.
        private static readonly HashSet<string> NeedsInternetServices = new(StringComparer.OrdinalIgnoreCase)
        {
            // Microsoft cloud & sync
            "OneSyncSvc",     // Sync Host (mail, contacts, calendar)
            "WpnService",     // Windows Push Notifications System Service
            "WpnUserService", // Windows Push Notifications User Service
            "TokenBroker",    // Web Account Manager
            "wlidsvc",        // Microsoft Account Sign-in Assistant
            "CDPSvc",         // Connected Devices Platform Service
            "CDPUserSvc",     // Connected Devices Platform User Service
            "DiagTrack",      // Connected User Experiences and Telemetry
            "dmwappushservice", // Device Management WAP Push

            // Time synchronization
            "W32Time",        // Windows Time

            // Remote access & management
            "TermService",    // Remote Desktop Services
            "SessionEnv",     // Remote Desktop Configuration
            "UmRdpService",   // Remote Desktop Services UserMode Port Redirector
            "RemoteRegistry", // Remote Registry
            "WinRM",          // Windows Remote Management
            "BITS",           // Background Intelligent Transfer Service (downloads)

            // Browser & web
            "edgeupdate",     // Microsoft Edge Update Service
            "edgeupdatem",    // Microsoft Edge Update Service (manual)
            "gupdate",        // Google Update Service
            "gupdatem",       // Google Update Service (manual)
            "MicrosoftEdgeElevationService", // Microsoft Edge Elevation

            // Cloud storage & backup
            "CloudBackupRestoreSvc", // Cloud Backup/Restore

            // Print via internet
            "Spooler",        // Print Spooler (needed for network printing)

            // Location & maps
            "lfsvc",          // Geolocation Service
            "MapsBroker",     // Downloaded Maps Manager

            // Delivery Optimization (P2P updates)
            "DoSvc",          // Delivery Optimization

            // App store
            "InstallService", // Microsoft Store Install Service
            "ClipSVC",        // Client License Service (MS Store apps)
            "AppXSvc",        // AppX Deployment Service

            // Network discovery
            "FDResPub",       // Function Discovery Resource Publication
            "fdPHost",        // Function Discovery Provider Host
            "SSDPSRV",        // SSDP Discovery
            "upnphost",       // UPnP Device Host

            // Xbox & Gaming
            "XblAuthManager", // Xbox Live Auth Manager
            "XblGameSave",    // Xbox Live Game Save
            "XboxGipSvc",     // Xbox Accessory Management
            "XboxNetApiSvc",  // Xbox Live Networking Service

            // Cortana & search
            "WSearch",        // Windows Search (web results)
        };

        /// <summary>
        /// Classifies a service by its service name.
        /// </summary>
        public static ServiceImportance Classify(string serviceName)
        {
            if (string.IsNullOrEmpty(serviceName))
                return ServiceImportance.Unknown;

            if (CriticalServices.Contains(serviceName))
                return ServiceImportance.Critical;

            if (NeedsInternetServices.Contains(serviceName))
                return ServiceImportance.NeedsInternet;

            // Check for user-service variants (e.g. "OneSyncSvc_12345")
            foreach (var svc in NeedsInternetServices)
            {
                if (serviceName.StartsWith(svc + "_", StringComparison.OrdinalIgnoreCase))
                    return ServiceImportance.NeedsInternet;
            }
            foreach (var svc in CriticalServices)
            {
                if (serviceName.StartsWith(svc + "_", StringComparison.OrdinalIgnoreCase))
                    return ServiceImportance.Critical;
            }

            return ServiceImportance.Unknown;
        }

        /// <summary>
        /// Returns a user-friendly tooltip for the importance level.
        /// </summary>
        public static string GetImportanceTooltip(ServiceImportance importance)
        {
            return importance switch
            {
                ServiceImportance.Critical => "Critical: This service is vital for Windows or networking. Blocking it may break your system.",
                ServiceImportance.NeedsInternet => "Needs Internet: This service requires internet access to function properly.",
                _ => string.Empty
            };
        }
    }
}
