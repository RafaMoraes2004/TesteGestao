using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace AutoWorkshopPro.UI.Converters
{
    public class StatusToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                return status switch
                {
                    "Aberta" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3B82F6")), // Azul
                    "Em Andamento" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F59E0B")), // Laranja
                    "Aguardando Peças" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8B5CF6")), // Roxo
                    "Concluída" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#10B981")), // Verde
                    "Cancelada" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EF4444")), // Vermelho
                    _ => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6B7280")) // Cinza
                };
            }
            return new SolidColorBrush(Colors.Gray);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}