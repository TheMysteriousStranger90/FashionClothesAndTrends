using AutoMapper;
using FashionClothesAndTrends.Application.Mapping;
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
}
