#nullable enable
using AuraShield.Models;
using AuraShield.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.ComponentModel;

namespace AuraShield.Views
{
    public sealed partial class FirewallPage : Page
    {
        public FirewallViewModel ViewModel { get; }

        public FirewallPage()
        {
            this.InitializeComponent();
            ViewModel = FirewallViewModel.Instance;
            this.DataContext = ViewModel;
            this.Loaded += FirewallPage_Loaded;
            this.Unloaded += FirewallPage_Unloaded;
            ViewModel.PropertyChanged += OnViewModelPropertyChanged;
        }

        private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ViewModel.AllowedDisplayItems) ||
                e.PropertyName == nameof(ViewModel.BlockedDisplayItems))
            {
                UpdateCountLabels();
            }
        }

        private void FirewallPage_Loaded(object sender, RoutedEventArgs e)
        {
            _ = LoadAsync();
        }

        private async System.Threading.Tasks.Task LoadAsync()
        {
            await ViewModel.EnsureLoadedAsync();
            UpdateCountLabels();
        }

        private void FirewallPage_Unloaded(object sender, RoutedEventArgs e)
        {
            ViewModel.PropertyChanged -= OnViewModelPropertyChanged;
        }

        private void SearchBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
        {
            ViewModel.SearchText = sender.Text;
            UpdateCountLabels();
        }

        private void UpdateCountLabels()
        {
            AllowedCountText.Text = $"({ViewModel.AllowedDisplayItems.Count})";
            BlockedSectionCountText.Text = $"({ViewModel.BlockedDisplayItems.Count})";
        }

        private void ServiceToggle_Toggled(object sender, RoutedEventArgs e)
        {
            // Guard: skip events fired during RebuildDisplayItems collection replacement
            if (ViewModel.IsRebuilding) return;
            if (sender is ToggleSwitch toggle && toggle.DataContext is ServiceInfo service)
            {
                ViewModel.ToggleServiceBlockCommand.Execute(service);
            }
        }

        private void GroupToggle_Toggled(object sender, RoutedEventArgs e)
        {
            if (ViewModel.IsRebuilding) return;
            if (sender is ToggleSwitch toggle && toggle.DataContext is ServiceGroupInfo group)
            {
                ViewModel.ToggleGroupBlockCommand.Execute(group);
            }
        }
    }

    public class FirewallItemTemplateSelector : DataTemplateSelector
    {
        public DataTemplate? ServiceTemplate { get; set; }
        public DataTemplate? GroupTemplate { get; set; }

        protected override DataTemplate SelectTemplateCore(object item)
        {
            if (item is ServiceGroupInfo)
                return GroupTemplate!;
            return ServiceTemplate!;
        }

        protected override DataTemplate SelectTemplateCore(object item, DependencyObject container)
        {
            return SelectTemplateCore(item);
        }
    }
}
