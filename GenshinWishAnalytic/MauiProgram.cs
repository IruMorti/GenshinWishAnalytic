using GenshinWishAnalytic.Components.Models;
using GenshinWishAnalytic.Components.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using MudBlazor.Services;

namespace GenshinWishAnalytic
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
                });

            builder.Configuration.AddJsonFile("//", optional: true, reloadOnChange: false);
            builder.Services.AddMauiBlazorWebView();
            builder.Services.AddMudServices();

            builder.Services.AddScoped<WishHistoryManager>();
            builder.Services.AddScoped<BannerHistoryScraper>();
            builder.Services.AddScoped<WishHistoryStorage>();
            builder.Services.AddScoped<UrlBuilder>();
            builder.Services.AddScoped<WishAPIConnector>();
            builder.Services.AddScoped<WishAppState>();
            builder.Services.AddScoped<NotificationService>();
#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
