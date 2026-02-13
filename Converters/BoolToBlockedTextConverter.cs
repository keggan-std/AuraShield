using Microsoft.UI.Xaml.Data;
using System;

namespace AuraShield.Converters
{
    public class BoolToBlockedTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is bool isBlocked)
            {
                return isBlocked ? "Blocked" : "Allowed";
            }
            return "Unknown";
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}
