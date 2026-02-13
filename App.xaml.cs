#nullable enable
using AuraShield.Services;
using AuraShield.Views; // For MainPage
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls; // For Frame
using Microsoft.UI.Xaml.Navigation;
using System;
// Removed: using Windows.ApplicationModel; // No longer needed after removing Suspending event

namespace AuraShield
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        public Window? MainWindow { get; private set; } // Made nullable
        private ThemeSchedulerService _themeSchedulerService;

        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            this.InitializeComponent();

            // Load and apply the saved theme preference
            AppTheme savedTheme = ThemeService.GetSavedTheme();
            ThemeService.SetApplicationTheme(savedTheme);

            _themeSchedulerService = new ThemeSchedulerService();
            // No longer checking IsScheduleEnabled here, will manage scheduler state based on user settings in ViewModel
            // For now, it will be started/stopped when the app is activated/deactivated if schedule is enabled.
            // This simplifies the app lifecycle management for scheduling.

            // Removed: this.Suspending += App_Suspending; // No longer using Suspending event for now
        }

        // Removed: App_Suspending method. If needed later, handle Window.Closed event or similar for desktop apps.

        /// <summary>
        /// Invoked when the application is launched normally by the end user.  Other entry points
        /// will be used such as when the application is launched to open a specific file.
        /// </summary>
        /// <param name="e">Details about the launch request and process.</param>
        protected override void OnLaunched(LaunchActivatedEventArgs e)
        {
            MainWindow = new Window(); // Assign to public property
            MainWindow.Activate();

            // Set the title bar theme after the window is activated
            ThemeService.SetTitleBarTheme(MainWindow);

            if (MainWindow.Content is not Frame rootFrame)
            {
                rootFrame = new Frame();
                rootFrame.NavigationFailed += OnNavigationFailed;
                MainWindow.Content = rootFrame;
            }

            // Ensure the rootFrame is set before navigating
            if (rootFrame.Content == null)
            {
                rootFrame.Navigate(typeof(MainPage), e.Arguments);
            }
        }

        /// <summary>
        /// Invoked when Navigation to a certain page fails
        /// </summary>
        /// <param name="sender">The Frame which failed navigation</param>
        /// <param name="e">Details about the navigation failure</param>
        void OnNavigationFailed(object sender, NavigationFailedEventArgs e)
        {
            throw new Exception("Failed to load Page " + e.SourcePageType.FullName);
        }
    }
}
