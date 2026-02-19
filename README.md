# AuraShield

A Windows desktop application built with WinUI 3 for automatic theme scheduling and firewall service management.

**Current Version**: 1.1.0

## Features

### Theme Management
- **System / Light / Dark**: Choose your app theme or follow the Windows system setting
- **Windows System Theme Control**: Schedules change the actual Windows dark/light mode via registry
- **Manual Schedule**: Set custom start/end times for dark mode
- **Sunrise / Sunset Auto-Schedule**: Detects your location (GPS or IP-based) and automatically switches themes at sunrise and sunset using offline solar calculations
- **Real-time Sync**: Theme changes apply instantly to both the app and title bar

### Firewall Service Management
- **Grouped by Executable**: Services sharing the same `.exe` are grouped together (svchost services remain individual)
- **Group Toggle**: Block/unblock all services in a group with one switch
- **Search & Filter**: Find services by name, company, or description; filter by Running / Stopped / Auto-start
- **Service Importance Classification**: Services tagged as **CRITICAL** (red) or **NEEDS NET** (blue) so you know what's safe to block
- **Info Flyouts**: Click the info button to see description, executable path, company name, and start mode
- **Status Indicators**: Green (running), gray (stopped), orange (other) dots with start-mode badges
- **Service Cache**: Services cached locally for instant load; manual refresh pulls fresh data from WMI
- **Background Processing**: Firewall checks and toggle operations run on background threads to keep the UI responsive

### Interactive Dashboard
- Clickable status cards showing protection status, blocked service count, and current theme
- Cards navigate directly to Firewall or Settings pages
- Quick action buttons for common tasks

## Technology Stack

| Component | Version |
|-----------|---------|
| Framework | .NET 10.0 |
| UI | WinUI 3 (Windows App SDK) |
| Architecture | MVVM (CommunityToolkit.Mvvm 8.4.0) |
| Target | Windows 10 Build 19041+ |
| Platforms | x86, x64, ARM64 |
| Packaging | Unpackaged (no MSIX required) |

### Dependencies
- **CommunityToolkit.Mvvm** 8.4.0 - MVVM source generators
- **WindowsFirewallHelper** 2.2.0.86 - Application firewall rules
- **System.Management** 10.0.2 - WMI service enumeration
- **SolarCalculator** 3.6.0 - Offline sunrise/sunset calculation

## Project Structure

```
AuraShield/
├── Views/                # XAML pages and code-behind
│   ├── MainPage.xaml     # NavigationView shell
│   ├── HomePage.xaml     # Dashboard with status cards
│   ├── FirewallPage.xaml # Grouped service list with search/filter
│   └── SettingsPage.xaml # Theme + schedule configuration
├── ViewModels/           # MVVM ViewModels
│   ├── HomeViewModel.cs  # Dashboard data (async refresh)
│   ├── FirewallViewModel.cs # Singleton, grouped services, batch firewall checks
│   └── SettingsViewModel.cs # Theme + schedule + location
├── Services/             # Business logic
│   ├── ThemeService.cs           # Theme persistence + Windows registry
│   ├── ThemeSchedulerService.cs  # Singleton timer, dedup, sunrise/sunset
│   ├── FirewallService.cs        # COM API + WindowsFirewallHelper
│   ├── ServiceMonitorService.cs  # Bulk WMI query with caching
│   ├── ServiceCacheService.cs    # JSON cache with 24h expiration
│   ├── ServiceImportanceService.cs # Critical/NeedsInternet classification
│   ├── LocationService.cs        # GPS + IP geolocation
│   └── SunTimesService.cs        # SolarCalculator wrapper
├── Models/               # Data models
│   ├── ServiceInfo.cs    # Service with observable IsBlocked
│   └── ServiceGroupInfo.cs # Group header with children
├── Converters/           # XAML value converters
│   ├── BoolToVisibilityConverter.cs
│   └── FirewallConverters.cs # Status, importance badge/color/tooltip
└── Assets/               # App icons and resources
```

## Getting Started

### Prerequisites
- Windows 10 (Build 19041) or later
- .NET 10.0 SDK
- Visual Studio 2022 or VS Code with C# extension
- **Administrator privileges** (required for firewall operations)

### Build & Run

```bash
git clone https://github.com/keggan-std/AuraShield.git
cd AuraShield
dotnet restore
dotnet build
dotnet run
```

### Platform-Specific Publish

```bash
dotnet publish -c Release -r win-x64
dotnet publish -c Release -r win-x86
dotnet publish -c Release -r win-arm64
```

## Usage

### Theme Settings
1. Open **Settings** and choose Light, Dark, or System Default
2. Enable **Scheduled Theme Change** to auto-switch Windows theme
3. Choose **Manual** (set times) or **Auto (Sunrise / Sunset)**
4. For sunrise/sunset mode, click **Detect My Location** to get solar times

### Firewall Management
1. Open **Firewall** to see all Windows services grouped by executable
2. Use the search bar or status filter to find specific services
3. Toggle individual services or entire groups with the switch
4. Check importance badges: red **CRITICAL** means blocking may break Windows; blue **NEEDS NET** means the service needs internet to function
5. Click the info button on any service for details
6. Click **Refresh** to pull fresh data from WMI

## Architecture

MVVM with clean separation of concerns:
- **Views** use `x:Bind` for ViewModel properties and `{Binding}` in DataTemplates
- **ViewModels** use CommunityToolkit.Mvvm source generators (`[ObservableProperty]`, `[RelayCommand]`)
- **Services** are stateless utilities (except singletons for scheduler and firewall VM)
- Settings persisted to `%LOCALAPPDATA%\AuraShield\settings.json` (file-based, not LocalSettings)
- Service cache at `%LOCALAPPDATA%\AuraShield\service_cache.json` with 24h expiration
- Firewall rules use deterministic names: `AuraShield_Service_{name}_{In|Out}`

## License

This project is licensed under the MIT License - see the LICENSE file for details.
