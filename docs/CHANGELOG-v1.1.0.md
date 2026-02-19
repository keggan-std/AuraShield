# AuraShield v1.1.0 — Changelog

## Overview

Major overhaul of the Firewall page, interactive Home dashboard, Windows system theme scheduling with sunrise/sunset support, light theme fixes, and service importance classification.

---

## New Features

### Service Importance Classification
- Services are now tagged as **CRITICAL** (red badge) or **NEEDS NET** (blue badge) in the firewall list
- **Critical** services are vital for Windows, networking, or security — blocking them may break the OS
- **Needs Internet** services require internet to function (updates, cloud sync, time sync, etc.) but are safe to block if unused
- Curated database of ~80 well-known service names with classifications
- Hover over any badge to see a tooltip explaining what it means
- File: `Services/ServiceImportanceService.cs`

### Firewall Page Overhaul
- **Grouped by executable**: Services sharing the same `.exe` are grouped together (except `svchost.exe` services which remain individual)
- **Group toggle**: Block/unblock all services in a group with one toggle
- **Search bar**: Filter services by name, service name, company, or description
- **Status filter**: ComboBox to filter by All / Running / Stopped / Auto-start
- **Expander sections**: "Allowed" and "Blocked / Restricted" sections with item counts
- **Info flyouts**: Click the info button on any service to see description, executable path, company name, and start mode
- **Status dots**: Green (running), gray (stopped), orange (other) indicator dots
- **Start mode badges**: Shows "Auto", "Manual", "Disabled" etc. as inline badges
- **Service cache**: Services are cached to `%LOCALAPPDATA%\AuraShield\service_cache.json` — instant load on subsequent visits, manual refresh via button pulls fresh data from WMI

### Interactive Home Dashboard
- All 3 status cards (Protection, Blocked Services, Theme) are now clickable buttons
- Protection card → navigates to Firewall page
- Blocked count card → navigates to Firewall page
- Theme card → navigates to Settings page
- Live data: blocked count from firewall rules, current theme name, schedule status

### Windows System Theme Scheduling
- **Sunrise/Sunset mode**: Automatically switches Windows system theme based on solar times
- **Location detection**: Tries Windows Geolocation API, falls back to IP-based (`ipinfo.io`)
- **SolarCalculator**: Offline sunrise/sunset calculation — no API calls needed after initial location
- **Registry-based**: Sets `AppsUseLightTheme` + `SystemUsesLightTheme` in `HKCU\SOFTWARE\Microsoft\Windows\CurrentVersion\Themes\Personalize`
- **Daily recalculation**: Cached sun times auto-refresh when the date changes
- Settings UI: Radio buttons for Manual vs Auto (Sunrise/Sunset), location card with detect button, sunrise/sunset time display

---

## Bug Fixes

### Light Theme Fix
- Removed hardcoded `WhiteBrush`/`BlackBrush` from `App.xaml` that broke light theme
- `PrimaryAction` button style now based on WinUI's built-in `AccentButtonStyle` — auto-adapts foreground/hover/pressed states for both themes
- "System Default" theme now correctly uses `ElementTheme.Default` instead of manual luminance detection — lets WinUI follow the OS automatically
- Title bar theme detection fixed for Default mode — reads registry instead of guessing

### Firewall Page Freeze Fix
- **Singleton ViewModel**: `FirewallViewModel.Instance` persists across navigation — no more re-creating/reloading on every tab switch
- **Load once**: Full WMI + cache load only happens on first visit
- **Background firewall check**: `IsServiceBlocked()` COM calls now run on `Task.Run()` background thread instead of UI thread
- **Quick refresh on revisit**: Subsequent visits only re-check firewall blocked states (fast background operation), not the full service list

---

## UI Improvements

- **About section** pinned to bottom of Home page (always visible, doesn't scroll away)
- **Breathing space**: Increased margins from 24px to 32px on all pages (top, sides), 28px top padding
- **Tile buttons**: Increased card padding from 16px to 20px, StackPanel spacing from 8 to 10 for more vertical breathing room
- **Quick action buttons**: Increased padding to `16,14` for more clickable area
- **Version** updated to 1.1.0

---

## Architecture Changes

### New Files Created
| File | Purpose |
|------|---------|
| `Models/ServiceGroupInfo.cs` | Group header model with `Children` collection, `IsExpanded`, `IsBlocked` |
| `Services/ServiceCacheService.cs` | JSON cache at `%LOCALAPPDATA%\AuraShield\service_cache.json` |
| `Services/ServiceImportanceService.cs` | Curated lookup of critical/internet-dependent services |
| `Services/LocationService.cs` | GPS + IP-based geolocation |
| `Services/SunTimesService.cs` | SolarCalculator wrapper |
| `ViewModels/HomeViewModel.cs` | Dashboard data binding |
| `Converters/BoolToVisibilityConverter.cs` | `bool` → `Visible`/`Collapsed` |

### Files Modified
| File | Changes |
|------|---------|
| `AuraShield.csproj` | Added `SolarCalculator 3.6.0` NuGet |
| `App.xaml` | Removed `WhiteBrush`/`BlackBrush`, rebased `PrimaryAction` on `AccentButtonStyle` |
| `Models/ServiceInfo.cs` | Added `StartMode`, `Description`, `CompanyName`, `ImagePath`, `IsChildOfGroup`, `Importance` |
| `Services/ServiceMonitorService.cs` | Single bulk WMI query, `FileVersionInfo` for company, importance classification |
| `Services/ThemeService.cs` | Windows system theme via registry, schedule mode, location, cached sun times, fixed Default theme |
| `Services/ThemeSchedulerService.cs` | Manual + SunriseSunset modes, `DispatcherQueue` UI dispatch |
| `ViewModels/FirewallViewModel.cs` | Singleton, grouping/search/filter, cache, background firewall check |
| `ViewModels/SettingsViewModel.cs` | Schedule mode, location detect, sun times display |
| `Views/FirewallPage.xaml` | `DataTemplateSelector`, search/filter bar, expander sections, importance badges |
| `Views/FirewallPage.xaml.cs` | Template selector, status/importance converters, singleton ViewModel |
| `Views/HomePage.xaml` | Clickable cards, about pinned to bottom, breathing space |
| `Views/HomePage.xaml.cs` | ViewModel binding, card click navigation |
| `Views/SettingsPage.xaml` | Schedule mode radios, location card, breathing space |
| `Views/SettingsPage.xaml.cs` | Schedule mode handler |
| `Views/MainPage.xaml.cs` | `NavigateToPage` helper |

### NuGet Dependencies
- **Added**: `SolarCalculator 3.6.0` (offline sunrise/sunset, .NET 10 compatible)
- Existing: `CommunityToolkit.Mvvm 8.4.0`, `System.Management 10.0.2`, `WindowsFirewallHelper 2.2.0.86`

---

## Build
- `dotnet build --no-restore` → **0 errors, 0 warnings**
