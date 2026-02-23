using Microsoft.Extensions.Logging;
using RestaurantApp.ViewModels;
using RestaurantApp.Views;
using RestaurantApp.Services;

namespace RestaurantApp
{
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
            builder.Services.AddSingleton<BaseViewModel>();
            builder.Services.AddSingleton<MapViewModel>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<MapPage>();

            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<RestaurantViewModel>();
            builder.Services.AddSingleton<RestaurantPage>();

            builder.Services.AddSingleton<OSMService>();
#endif

            return builder.Build();
        }
    }
}
