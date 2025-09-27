using MauiAppTest1.Services;
using MauiAppTest1.Shared.Services;
using Microsoft.Extensions.Logging;

namespace MauiAppTest1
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

            // Configure Services
            ConfigureServices(builder.Services);

            // Configure Blazor
            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            // Platform-specific services
            services.AddSingleton<IFormFactor, FormFactor>();
            
            // HTTP client for API calls
            services.AddHttpClient();
            
            // Business services (add as needed)
            services.AddScoped<IDataService, DataService>();
        }
    }
}