using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using AutoWorkshopPro.Domain.Enums;

namespace AutoWorkshopPro.UI.Converters
{
    public class RoleToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not UserRole currentRole || parameter is not string allowedRolesString)
                return Visibility.Collapsed;

            var allowedRoles = allowedRolesString.Split(',');

            foreach (var role in allowedRoles)
            {
                if (Enum.TryParse<UserRole>(role.Trim(), out var allowedRole))
                {
                    if (currentRole == allowedRole)
                        return Visibility.Visible;
                }
            }

            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}