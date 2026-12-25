using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Infrastructure.Context;
using FashionClothesAndTrends.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace FashionClothesAndTrends.Infrastructure.Tests.Repositories;

public class GenericRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;

    public GenericRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _context = new ApplicationDbContext(options);
    }

    [Fact]
    public async Task ListAllAsync_WithCancelledToken_Throws()
    {
        var repository = new GenericRepository<ClothingBrand>(_context);

        var act = () => repository.ListAllAsync(new CancellationToken(canceled: true));

        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    [Fact]
    public async Task GetByIdAsync_WithTokenOverload_StillFindsTheEntityByKey()
    {
        var brand = new ClothingBrand { Id = Guid.NewGuid(), Name = "Prada", Description = "Milan" };
        _context.ClothingBrands.Add(brand);
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        var found = await new GenericRepository<ClothingBrand>(_context).GetByIdAsync(brand.Id, CancellationToken.None);

        found!.Name.Should().Be("Prada");
    }

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
