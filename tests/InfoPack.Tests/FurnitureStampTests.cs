using InfoPack.Core;
using Xunit;

namespace InfoPack.Tests;

/// <summary>The home storages are only looked for again when this number changes, so everything that moves one must change it.</summary>
public class FurnitureStampTests
{
    [Fact]
    public void Nothing_changed_gives_the_same_number()
    {
        Assert.Equal(Home().Value, Home().Value);
    }

    [Theory]
    [InlineData(2, 10, 0, 7, 70, 10)]
    [InlineData(1, 11, 0, 7, 70, 10)]
    [InlineData(1, 10, 70, 7, 70, 10)]
    [InlineData(1, 10, 0, 8, 70, 10)]
    [InlineData(1, 10, 0, 7, 71, 10)]
    [InlineData(1, 10, 0, 7, 70, 12)]
    public void Another_player_map_basket_or_furniture_gives_another(long player, int homeMap, int basket, long id, int config, int map)
    {
        var stamp = new FurnitureStamp(player, homeMap, basket);

        stamp.Add(id, config, map);

        Assert.NotEqual(Home().Value, stamp.Value);
    }

    [Fact]
    public void A_furniture_built_or_taken_away_gives_another()
    {
        var more = Home();

        more.Add(8, 70, 10);

        Assert.NotEqual(Home().Value, more.Value);
        Assert.NotEqual(Home().Value, new FurnitureStamp(1, 10, 0).Value);
    }

    private static FurnitureStamp Home()
    {
        var stamp = new FurnitureStamp(1, 10, 0);

        stamp.Add(7, 70, 10);

        return stamp;
    }
}
