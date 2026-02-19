#nullable enable
using AuraShield.Services;
using AuraShield.Views;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;

namespace AuraShield
{
    public partial class App : Application
    {
        public Window? MainWindow { get; private set; }

        public App()
        {
            this.InitializeComponent();

            AppTheme savedTheme = ThemeService.GetSavedTheme();
            ThemeService.SetApplicationTheme(savedTheme);
        }

        protected override void OnLaunched(LaunchActivatedEventArgs e)
        {
            MainWindow = new Window();

            if (MainWindow.Content is not Frame rootFrame)
            {
                rootFrame = new Frame();
                rootFrame.NavigationFailed += OnNavigationFailed;
                MainWindow.Content = rootFrame;
            }

            AppTheme savedTheme = ThemeService.GetSavedTheme();
            rootFrame.RequestedTheme = savedTheme switch
            {
                AppTheme.Light => ElementTheme.Light,
                AppTheme.Dark => ElementTheme.Dark,
                _ => ElementTheme.Default
            };

            if (rootFrame.Content == null)
            {
                rootFrame.Navigate(typeof(MainPage), e.Arguments);
            }

            ThemeService.SetTitleBarTheme(MainWindow);
            MainWindow.Activate();

            // Start theme scheduler if enabled
            if (ThemeService.GetIsScheduleEnabled())
            {
                ThemeSchedulerService.Instance.Start();
            }
        }

        void OnNavigationFailed(object sender, NavigationFailedEventArgs e)
        {
            throw new InvalidOperationException($"Failed to load Page {e.SourcePageType.FullName}");
        }
    }
}
