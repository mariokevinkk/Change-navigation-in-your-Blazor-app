using Microsoft.Extensions.Logging;
using MyBlazorHybridApp.Services;
using System.Net.Http;
using MyBlazorHybridApp.Shared.Services;
using MyBlazorHybridApp.Shared.Data;

namespace MyBlazorHybridApp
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

            // Add device-specific services used by the MyBlazorHybridApp.Shared project
            builder.Services.AddSingleton<IFormFactor, FormFactor>();

            // ✅ Registrasi PizzaService supaya bisa di-inject ke komponen Razor
            builder.Services.AddScoped<PizzaService>();

            builder.Services.AddMauiBlazorWebView();

            builder.Services.AddScoped<OrderState>();
            builder.Services.AddSingleton<SpecialsService>();
            builder.Services.AddScoped(sp => new HttpClient());

            // ✅ Registrasi HttpClient dengan BaseAddress pointing ke WebAPI
            builder.Services.AddHttpClient("PizzaAPI", client =>
            {
                client.BaseAddress = new Uri("https://localhost:7232/"); // jangan pakai /api/
            });

            // SQLite DbContext untuk MAUI local (opsional kalau perlu)
            builder.Services.AddSqlite<PizzaStoreContext>("Data Source=pizza.db");

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            using (var scope = builder.Services.BuildServiceProvider().CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<PizzaStoreContext>();
                if (db.Database.EnsureCreated())
                {
                    SeedData.Initialize(db);
                }
            }

            return builder.Build();
        }
    }
}
