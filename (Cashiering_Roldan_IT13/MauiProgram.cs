using Microsoft.Extensions.Logging;
using _Cashiering_Roldan_IT13.Data;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;

namespace _Cashiering_Roldan_IT13
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();
            builder.Services.AddMudServices();
                        // TODO: Move connection string to a secure configuration file
            var connectionString = "Server=LAPTOP-1ERS664U\\SQLEXPRESS;Database=DB_Cashiering_Roldan_IT13;Trusted_Connection=True;TrustServerCertificate=True;";
            builder.Services.AddDbContextFactory<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

            builder.Services.AddScoped<ProductService>();

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            var app = builder.Build();

            // Create the database if it doesn't exist
            using (var scope = app.Services.CreateScope())
            {
                var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();
                using (var dbContext = dbContextFactory.CreateDbContext())
                {
                    dbContext.Database.EnsureCreated();
                }
            }

            return app;
        }
    }
}
