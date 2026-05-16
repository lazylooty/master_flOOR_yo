using System.Globalization;

namespace master_floor.Converters;

public class EditTitleConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool isEditing && isEditing)
            return "Редактирование партнера";
        return "Добавление нового партнера";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}