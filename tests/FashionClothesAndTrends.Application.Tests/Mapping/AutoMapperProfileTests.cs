using AutoMapper;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Mapping;
using FashionClothesAndTrends.Domain.Entities;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;

namespace FashionClothesAndTrends.Application.Tests.Mapping;

public class AutoMapperProfileTests
{
    [Fact]
    public void AutoMapperProfile_Configuration_CompilesAllMaps()
    {
        var configuration = new MapperConfiguration(
            cfg => cfg.AddProfile<AutoMapperProfile>(), NullLoggerFactory.Instance);

        var act = () => configuration.CompileMappings();

        act.Should().NotThrow();
    }

    [Fact]
    public void ShippingAddress_ToDto_TakesTheRecipientFromTheAccount()
    {
        var address = new ShippingAddress
        {
            AddressLine = "1 Main St", City = "Kyiv", State = "Kyiv", PostalCode = "01001", Country = "Ukraine",
            User = new User { FirstName = "Olha", LastName = "Bondar", Gender = "f", DateOfBirth = new DateOnly(1990, 1, 1) }
        };

        var dto = CreateMapper().Map<AddressDto>(address);

        dto.FirstName.Should().Be("Olha");
        dto.LastName.Should().Be("Bondar");
        dto.AddressLine.Should().Be("1 Main St");
    }

    [Fact]
    public void AddressDto_ToShippingAddress_DoesNotTouchTheAccount()
    {
        var address = CreateMapper().Map<ShippingAddress>(new AddressDto { FirstName = "Gift", LastName = "Recipient" });

        address.User.Should().BeNull();
    }

    private static IMapper CreateMapper() => new MapperConfiguration(
        cfg => cfg.AddProfile<AutoMapperProfile>(), NullLoggerFactory.Instance).CreateMapper();
}
