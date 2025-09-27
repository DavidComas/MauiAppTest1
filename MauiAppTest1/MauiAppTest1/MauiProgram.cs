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
            ConfigureBlazor(builder.Services);

            // Configure Logging
            ConfigureLogging(builder);

            return builder.Build();
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            // Platform-specific services
            services.AddSingleton<IFormFactor, FormFactor>();
            
            // Add HTTP client for API calls
            services.AddHttpClient();
            
            // Add other business services here
            // services.AddScoped<IDataService, DataService>();
            // services.AddScoped<IAuthenticationService, AuthenticationService>();
        }

        private static void ConfigureBlazor(IServiceCollection services)
        {
            services.AddMauiBlazorWebView();

#if DEBUG
            services.AddBlazorWebViewDeveloperTools();
#endif
        }

        private static void ConfigureLogging(MauiAppBuilder builder)
        {
#if DEBUG
            builder.Logging.AddDebug();
            builder.Logging.SetMinimumLevel(LogLevel.Debug);
#else
            builder.Logging.SetMinimumLevel(LogLevel.Information);
#endif
        }
    }
}
