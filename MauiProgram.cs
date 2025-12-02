using Microsoft.Extensions.Logging;
using Buyalot.Data;
using Microsoft.Extensions.DependencyInjection;
using BuyAlotApp.Views;
using System.Globalization;

namespace BuyAlotApp
{
    public static class MauiProgram
    {
        public static IServiceProvider Services { get; private set; } = null!; // For XAML instantiation

        public static MauiApp CreateMauiApp()
        {
            // Set culture to South African Rand (ZAR)
            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-ZA");
            CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-ZA");
            
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "buyalot.db3"); // Database file path
            var database = new Database(dbPath);

            builder.Services.AddSingleton(database);

            builder.Services.AddSingleton<AppShell>();
            builder.Services.AddTransient<RegistrationPage>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<AddProductPage>();
            builder.Services.AddTransient<ViewProductsPage>();
            builder.Services.AddTransient<ViewCartPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            var app = builder.Build();
            Services = app.Services;
            return app;
        }
    }
}