#nullable enable
using AuraShield.Models;
using AuraShield.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using System;
using System.ServiceProcess;

namespace AuraShield.Converters
{
    public class StatusColorConverter : IValueConverter
    {
        private static readonly SolidColorBrush RunningBrush = new(Microsoft.UI.Colors.LimeGreen);
        private static readonly SolidColorBrush StoppedBrush = new(Microsoft.UI.Colors.Gray);
        private static readonly SolidColorBrush OtherBrush = new(Microsoft.UI.Colors.Orange);

        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is ServiceControllerStatus status)
            {
                return status switch
                {
                    ServiceControllerStatus.Running => RunningBrush,
                    ServiceControllerStatus.Stopped => StoppedBrush,
                    _ => OtherBrush
                };
            }
            return StoppedBrush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
            => throw new NotImplementedException();
    }

    public class ImportanceBadgeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is ServiceImportance importance)
            {
                return importance switch
                {
                    ServiceImportance.Critical => "CRITICAL",
                    ServiceImportance.NeedsInternet => "NEEDS NET",
                    _ => string.Empty
                };
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
            => throw new NotImplementedException();
    }

    public class ImportanceColorConverter : IValueConverter
    {
        private static readonly SolidColorBrush CriticalBrush = new(
            Microsoft.UI.ColorHelper.FromArgb(255, 200, 50, 50));
        private static readonly SolidColorBrush NeedsInternetBrush = new(
            Microsoft.UI.ColorHelper.FromArgb(255, 30, 120, 200));
        private static readonly SolidColorBrush TransparentBrush = new(Microsoft.UI.Colors.Transparent);

        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is ServiceImportance importance)
            {
                return importance switch
                {
                    ServiceImportance.Critical => CriticalBrush,
                    ServiceImportance.NeedsInternet => NeedsInternetBrush,
                    _ => TransparentBrush
                };
            }
            return TransparentBrush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
            => throw new NotImplementedException();
    }

    public class ImportanceVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is ServiceImportance importance && importance != ServiceImportance.Unknown)
                return Visibility.Visible;
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
            => throw new NotImplementedException();
    }

    public class ImportanceTooltipConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is ServiceImportance importance)
                return ServiceImportanceService.GetImportanceTooltip(importance);
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
            => throw new NotImplementedException();
    }
}
