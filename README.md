# AuraShield

A professional Windows desktop application built with WinUI 3 that provides automatic theme scheduling and comprehensive firewall service management.

**Current Version**: 1.0.1

## Features

### 🎨 Theme Management

- **Automatic Theme Scheduling**: Automatically switches between light and dark modes based on time of day or user-defined schedules
- **Manual Theme Control**: Switch between light, dark, and automatic modes at any time
- **Schedule Configuration**: Set custom time-based theme transitions for your preferred working environment
- **Real-time Theme Synchronization**: Saves theme preferences and schedules automatically

### 🔒 Firewall Service Management

- **Service Discovery**: Comprehensive view of all Windows services and their firewall access status
- **Service Details**: Display service information including parent process relationships
- **Access Control**:
    - Block/allow individual services from firewall access
    - Block services globally across all network access
    - Block entire applications as a parent to prevent internet access
    - Apply restrictions individually or in bulk
- **Real-time Monitoring**: Monitor active services and their firewall status

## Technology Stack

- **Framework**: .NET 10.0
- **UI Framework**: WinUI 3
- **Target Platform**: Windows 10.0.19041.0 and later
- **Architecture**: MVVM (Model-View-ViewModel) with Community Toolkit
- **Supported Platforms**: x86, x64, ARM64
- **Language Version**: C# 14.0

## Version History

### v1.0.1 (Current)
**New Features & Improvements:**
- ✨ Refactored SettingsViewModel with partial property support for WinUI 3 AOT compatibility
- 🔧 Fixed nullable reference type handling throughout codebase
- 📋 Improved MVVM Toolkit integration with proper partial property definitions
- 🎯 Enhanced theme scheduler service with null-safe operations
- 🔨 Fixed project configuration issues in solution file
- 📦 Full support for .NET 10 with platform-specific builds (x86, x64, ARM64)

### v1.0.0
- Initial release with core theme management and firewall service features

## Project Structure

```
AuraShield/
├── Views/              # XAML UI pages
│   ├── HomePage.xaml
│   ├── FirewallPage.xaml
│   └── SettingsPage.xaml
├── ViewModels/         # MVVM ViewModels
│   ├── MainViewModel.cs
│   ├── FirewallViewModel.cs
│   └── SettingsViewModel.cs
├── Services/           # Business logic
│   ├── ThemeService.cs
│   ├── ThemeSchedulerService.cs
│   ├── FirewallService.cs
│   └── ServiceMonitorService.cs
├── Models/             # Data models
│   └── ServiceInfo.cs
├── Converters/         # XAML value converters
│   └── BoolToBlockedTextConverter.cs
└── Assets/             # App resources and icons
```

## Getting Started

### Prerequisites

- Windows 10 (Build 19041) or later
- .NET 10.0 SDK
- Visual Studio 2022 or Visual Studio Code with C# extension
- Administrator privileges (for firewall operations)

### Installation & Build

1. Clone the repository:

```bash
git clone https://github.com/keggan-std/AuraShield.git
cd AuraShield
```

2. Create and switch to develop branch (if working on new features):

```bash
git checkout -b develop
git checkout -b feature/your-feature-name
```

3. Restore NuGet packages:

```bash
dotnet restore
```

4. Build the project:

```bash
# Debug build
dotnet build -c Debug

# Release build
dotnet build -c Release
```

5. Run the application (requires admin privileges):

```bash
dotnet run
```

### Platform-Specific Builds

Build for specific platforms:

```bash
# x64 (recommended)
dotnet publish -c Release -r win-x64

# x86
dotnet publish -c Release -r win-x86

# ARM64
dotnet publish -c Release -r win-arm64
```

## Usage

### Theme Settings

1. Open the **Settings** page
2. Select your preferred theme mode:
    - **Light**: Always use light theme
    - **Dark**: Always use dark theme
    - **System Default**: Follow Windows system theme settings
3. Enable **Scheduled Theme Change** for automatic switching
4. If enabled, configure:
    - **Dark Mode Start Time**: When to switch to dark theme
    - **Dark Mode End Time**: When to switch back to light theme
5. Changes apply immediately and are saved automatically

### Firewall Management

1. Open the **Firewall** page
2. View all services with firewall access
3. Click on a service to see details:
    - Service name and description
    - Parent application
    - Current firewall status
4. Use action buttons to:
    - Block individual service access
    - Block service globally
    - Block parent application entirely

## Build & Development

### Normal Build (Recommended)

Use standard MSBuild for development builds:

```bash
dotnet build -c Debug
dotnet build -c Release
```

### Run Tests

```bash
dotnet test
```

## Architecture

The application follows MVVM architecture with proper separation of concerns:

- **Views**: XAML-based UI components with data binding
- **ViewModels**: Contain presentation logic and handle user interactions with MVVM Toolkit
- **Services**: Encapsulate business logic for themes, firewall, and system monitoring
- **Models**: Define data structures for services and application state
- **Converters**: XAML value converters for UI transformations

### Key Improvements in v1.0.1

- **Nullable Reference Types**: Full `#nullable enable` support with proper null checks
- **Partial Properties**: MVVM Toolkit partial properties for WinRT compatibility
- **Property Change Subscriptions**: Automatic saving of settings on property changes
- **Service Architecture**: Clean separation between business logic and UI

## Contributing

Contributions are welcome! Please follow these steps:

1. Create a feature branch from `develop`: `git checkout -b feature/your-feature`
2. Commit your changes: `git commit -am 'Add new feature'`
3. Push to the branch: `git push origin feature/your-feature`
4. Open a Pull Request to `develop`

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Author

Created as a professional Windows application for system administrators and power users.

## Support

For issues, questions, or suggestions, please open an issue on the GitHub repository.

## Changelog

All notable changes to this project are documented in the [CHANGELOG.md](CHANGELOG.md) file.
