using Microsoft.Extensions.Logging;
using master_floor.Services;
using master_floor.Converters;

namespace master_floor;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // Регистрация сервисов
        builder.Services.AddSingleton<ApiService>();

        // Регистрация конвертера
        builder.Services.AddSingleton<EditTitleConverter>();

        return builder.Build();
    }
}