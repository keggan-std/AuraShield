using Microsoft.UI.Xaml.Controls;

namespace AuraShield.Views
{
    public partial class MainPage : Page
    {
        public MainPage()
        {
            this.InitializeComponent();
            // Select the first menu item (Home) on load
            NavView.SelectedItem = NavView.MenuItems[0];
        }

        private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.IsSettingsSelected)
            {
                ContentFrame.Navigate(typeof(SettingsPage));
                return;
            }

            if (args.SelectedItemContainer is NavigationViewItem item && item.Tag is string tag)
            {
                switch (tag)
                {
                    case "HomePage":
                        ContentFrame.Navigate(typeof(HomePage));
                        break;
                    case "FirewallPage":
                        ContentFrame.Navigate(typeof(FirewallPage));
                        break;
                }
            }
        }
    }
}
