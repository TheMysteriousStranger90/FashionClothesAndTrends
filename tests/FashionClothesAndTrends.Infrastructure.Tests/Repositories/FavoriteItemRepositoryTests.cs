using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Infrastructure.Context;
using FashionClothesAndTrends.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace FashionClothesAndTrends.Infrastructure.Tests.Repositories;

public sealed class FavoriteItemRepositoryTests
{
    // The favorites page shows the same product card as the shop, so it needs the brand and the photos.
    [Fact]
    public async Task GetFavoritesByUserIdAsync_LoadsTheBrandAndPhotosOfEachItem()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using (var seed = new ApplicationDbContext(options))
        {
            var user = new User
            {
                Id = "user-1", UserName = "buyer", FirstName = "B", LastName = "Uyer", Gender = "f",
                DateOfBirth = new DateOnly(1990, 1, 1)
            };
            var item = new ClothingItem
            {
                Name = "Coat", Description = "Warm", Price = 100m,
                ClothingBrand = new ClothingBrand { Name = "Prada", Description = "Milan" },
                ClothingItemPhotos = [new ClothingItemPhoto { Url = "https://img/coat.jpg", PublicId = "coat", IsMain = true }]
            };
            seed.FavoriteItems.Add(new FavoriteItem { UserId = user.Id, User = user, ClothingItem = item });
            await seed.SaveChangesAsync();
        }

        await using var context = new ApplicationDbContext(options);
        var favorites = await new FavoriteItemRepository(context)
            .GetFavoritesByUserIdAsync("user-1", CancellationToken.None);

        var loaded = favorites.Should().ContainSingle().Which.ClothingItem;
        loaded.ClothingBrand.Name.Should().Be("Prada");
        loaded.ClothingItemPhotos.Should().ContainSingle();
    }
}
