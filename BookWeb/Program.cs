using BookWeb.Models.Models;
using BookWeb.Registrations;
using BookWeb.Service.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.OpenApi;
using Microsoft.OpenTelemetry;
using Stripe;

namespace BookWeb;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("1 - Inizio");

        var builder = WebApplication.CreateBuilder(args);

        Console.WriteLine("2 - Builder creato");

        // Initialize the Microsoft OpenTelemetry Distro with Azure Monitor export.
        builder.UseMicrosoftOpenTelemetry(options =>
        {
            options.Exporters = ExportTarget.AzureMonitor;
        });


        builder.Host.AddLoggingConfiguration();

        Console.WriteLine("3 - Logging configurato");

        // Configurazione Stripe
        StripeConfiguration.ApiKey =
            Environment.GetEnvironmentVariable("STRIPE_SECRET_KEY");

        // Registrazione dei servizi
        builder.Services.AddControllersWithViews()
        .AddMvcOptions(options =>
        {
            options.RespectBrowserAcceptHeader = true;
        });

        builder.Services.AddMemoryCache();
        builder.Services.AddRazorPages();
        builder.Services.AddHttpContextAccessor();

        builder.Services.AddSwaggerConfiguration();

        // Registrazioni personalizzate
        Console.WriteLine("4 - Prima AddDatabase");

        builder.Services.AddDatabase(builder.Configuration);

        Console.WriteLine("5 - Database registrato");

        builder.Services.AddRepositories();
        builder.Services.AddApplicationServices(builder.Configuration);
        builder.Services.AddJwtAuthentication(builder.Configuration);
        builder.Services.AddMapping();



        Console.WriteLine("6 - Servizi registrati");

        var app = builder.Build();

        Console.WriteLine("7 - App costruita");

        // Configurazione Swagger
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();

            app.UseSwaggerUI();
        }

        // Configurazione della pipeline HTTP
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();

        app.UseStaticFiles();

        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        // Routing MVC
        app.MapControllerRoute(
            name: "default",
            pattern: "{area=Customer}/{controller=Home}/{action=Index}/{id?}");

        app.MapRazorPages();

        Console.WriteLine("8 - Prima Seeder");

        AdminSeeder.SeedAdmin(app.Services);

        Console.WriteLine("9 - Seeder completato");

        Console.WriteLine("Prima di Run");
        app.Run();
        Console.WriteLine("Dopo Start");

        app.WaitForShutdown();

    }
}
