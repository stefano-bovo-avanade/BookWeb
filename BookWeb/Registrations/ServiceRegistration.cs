using BookWeb.Service.Service;
using BookWeb.Service.Service.IService;
using BookWeb.Utility.Authentication;
using BookWeb.Utility.Authorization;
using BookWeb.Utility.ShoppingCartHelper;
using StackExchange.Redis;

namespace BookWeb.Registrations;

public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services, IConfiguration Configuration)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IOrderDetailService, OrderDetailService>();
        services.AddScoped<IShoppingCartService, ShoppingCartService>();

        services.AddScoped<CartHelper>();
        services.AddScoped<UserAuthorizationService>();
        services.AddScoped<JwtService>();

        services.AddScoped<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender, BookWeb.Utility.EmailSender>();

        //services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
        services.AddScoped<IProductService, ProductService>();

        services.AddSingleton<IConnectionMultiplexer>(sp =>
        {
            var options = new ConfigurationOptions
            {
                EndPoints =
                {
                    { "diaphanous-humor-wide-16306.db.redis.io", 15539 }
                },
                    User = "default",
                    Password = "H6dvY69FLRMqlTSN6m0z1i2cYLcl22Wp",
                    Ssl = false,
                    AbortOnConnectFail = false
                };

            return ConnectionMultiplexer.Connect(options);
        });

        services.AddScoped<BookScanner>();
        services.AddScoped<BookImportService>();



        services.AddHostedService<BookScannerService>();


        //services.Configure<HostOptions>(x =>
        //    {
        //        x.ServicesStartConcurrently = true;
        //        x.ServicesStopConcurrently = false;
        //    });

        //services.AddHostedService<NewBookScannerService>();



        return services;
    }
}