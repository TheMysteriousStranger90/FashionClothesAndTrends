using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Entities.OrderAggregate;
using FashionClothesAndTrends.Infrastructure.Configurations;
using FashionClothesAndTrends.Infrastructure.SeedData;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FashionClothesAndTrends.Infrastructure.Context;

public class ApplicationDbContext : IdentityDbContext<User, AppRole, string,
    IdentityUserClaim<string>, AppUserRole, IdentityUserLogin<string>,
    IdentityRoleClaim<string>, IdentityUserToken<string>>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<ClothingItem> ClothingItems { get; set; }
    public DbSet<ClothingBrand> ClothingBrands { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<FavoriteItem> FavoriteItems { get; set; }
    public DbSet<Rating> Ratings { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<LikeDislike> LikesDislikes { get; set; }
    public DbSet<DeliveryMethod> DeliveryMethods { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<OrderHistory> OrderHistories { get; set; }
    public DbSet<OrderItemHistory> OrderItemHistories { get; set; }
    public DbSet<Wishlist> Wishlists { get; set; }
    public DbSet<WishlistItem> WishlistItems { get; set; }
    public DbSet<UserPhoto> UserPhotos { get; set; }
    public DbSet<ClothingItemPhoto> ClothingItemPhotos { get; set; }
    public DbSet<Coupon> Coupons { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfiguration(new UserConfiguration());
        builder.ApplyConfiguration(new AppRoleConfiguration());
        builder.ApplyConfiguration(new ClothingItemConfiguration());
        builder.ApplyConfiguration(new CommentConfiguration());
        builder.ApplyConfiguration(new RatingConfiguration());
        builder.ApplyConfiguration(new FavoriteConfiguration());
        builder.ApplyConfiguration(new LikeDislikeConfiguration());
        builder.ApplyConfiguration(new DeliveryMethodConfiguration());
        builder.ApplyConfiguration(new OrderItemConfiguration());
        builder.ApplyConfiguration(new OrderConfiguration());
        builder.ApplyConfiguration(new WishlistConfiguration());
        builder.ApplyConfiguration(new WishlistItemConfiguration());
        builder.ApplyConfiguration(new OrderHistoryConfiguration());
        builder.ApplyConfiguration(new OrderItemHistoryConfiguration());
        builder.ApplyConfiguration(new UserPhotoConfiguration());

        SeedDataInitializer.ContextSeed(builder);
    }
}
