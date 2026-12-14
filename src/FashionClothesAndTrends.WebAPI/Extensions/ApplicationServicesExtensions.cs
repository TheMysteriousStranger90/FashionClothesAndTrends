using FashionClothesAndTrends.Application.Helpers;
using FashionClothesAndTrends.Application.Mapping;
using FashionClothesAndTrends.Application.Services;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Application.UoW;
using FashionClothesAndTrends.Domain.Interfaces;
using FashionClothesAndTrends.Infrastructure.Context;
using FashionClothesAndTrends.Infrastructure.Repositories;
using FashionClothesAndTrends.Infrastructure.UoW;
using FashionClothesAndTrends.WebAPI.Realtime;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

namespace FashionClothesAndTrends.WebAPI.Extensions;

public static class ApplicationServicesExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services,
        IConfiguration config)
    {
        var sqlConnectionString = config.GetRequiredSqlConnectionString();
        var redisConnectionString = config.GetRequiredRedisConnectionString();

        services.AddDbContext<ApplicationDbContext>(options => { options.UseSqlServer(sqlConnectionString); });

        services.AddSingleton<IConnectionMultiplexer>(_ =>
        {
            var options = ConfigurationOptions.Parse(redisConnectionString, true);
            return ConnectionMultiplexer.Connect(options);
        });

        services.Configure<CloudinarySettings>(config.GetSection("CloudinarySettings"));

        services.AddSingleton<IResponseCacheService, ResponseCacheService>();
        services.AddScoped<IBasketService, BasketService>();

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // AutoMapper 15+ needs a licence key (free Community licence for non-commercial use);
        // without one it still maps but logs a licence warning at startup.
        services.AddAutoMapper(cfg => cfg.LicenseKey = config["AutoMapper:LicenseKey"],
            typeof(AutoMapperProfile));

        services.AddSingleton(TimeProvider.System);
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IOrderHistoryService, OrderHistoryService>();
        services.AddScoped<IWishlistService, WishlistService>();
        services.AddScoped<IDiscountNotificationSender, SignalRDiscountNotificationSender>();
        services.AddScoped<IRatingService, RatingService>();
        services.AddScoped<ILikeDislikeService, LikeDislikeService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IFavoriteItemService, FavoriteItemService>();
        services.AddScoped<ICommentService, CommentService>();
        // One client for the app: thread-safe, reuses its HTTP connections and keeps the key out of globals.
        services.AddSingleton<Stripe.IStripeClient>(_ => new Stripe.StripeClient(
            config["StripeSettings:SecretKey"]
            ?? throw new InvalidOperationException("Configuration key 'StripeSettings:SecretKey' is missing.")));
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IPhotoService, PhotoService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IClothingItemService, ClothingItemService>();
        services.AddScoped<ICouponService, CouponService>();

        services.AddSignalR();

        return services;
    }
}
