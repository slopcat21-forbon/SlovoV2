using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SlovoV2.Converters
{
    /// <summary>
    /// Converts a boolean value to Visibility.
    /// True = Visible, False = Collapsed by default.
    /// Use Inverted parameter to reverse the logic.
    /// </summary>
    public class BoolToVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// When true, True = Collapsed, False = Visible.
        /// </summary>
        public bool Inverted { get; set; }

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            bool boolValue = value is bool b && b;

            if (Inverted)
                boolValue = !boolValue;

            return boolValue ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Visibility visibility)
                return visibility == Visibility.Visible;

            return false;
        }
    }
}