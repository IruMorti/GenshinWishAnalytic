using GenshinWishAnalytic.Components.Models;
using GenshinWishAnalytic.Components.Services;
using Microsoft.Extensions.Configuration;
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

            builder.Services.AddSingleton<WishHistoryManager>();
            builder.Services.AddSingleton<BannerHistoryScraper>();
            builder.Services.AddSingleton<WishHistoryStorage>();
            builder.Services.AddSingleton<UrlBuilder>();
            builder.Services.AddSingleton<WishAPIConnector>();
            builder.Services.AddSingleton<ApiDataContext>();
#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
