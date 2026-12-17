using InfoPack.Core;
using Xunit;

namespace InfoPack.Tests;

public class InstanceStatsTests
{
    private const int Food = 1;
    private const int PetSupplies = 7;
    private const int AnimalFeed = 23;

    private static readonly float[] PotStew = { 30f, 5f, 0f, 2f, 0f };

    [Fact]
    public void A_dish_with_its_own_stats_shows_those_and_not_the_tables()
    {
        var own = new[] { 42.5f, 8f, 0f, 3f, 1f };

        Assert.Equal("[42.5,8,0,3,1]", InstanceStats.Json(Food, own, PotStew));
    }

    [Fact]
    public void An_item_without_its_own_stats_sends_null_so_the_page_keeps_the_table()
    {
        Assert.Equal("null", InstanceStats.Json(Food, null, PotStew));
        Assert.Equal("null", InstanceStats.Json(Food, System.Array.Empty<float>(), PotStew));
    }

    [Fact]
    public void A_short_list_takes_the_rest_from_the_table_like_the_game_does()
    {
        // ItemValueDisplayHelper.GetEffectiveVD uses the item's value only where its list reaches that stat.
        Assert.Equal("[50,6,0,2,0]", InstanceStats.Json(Food, new[] { 50f, 6f }, PotStew));
    }

    [Theory]
    [InlineData(PetSupplies)]
    [InlineData(AnimalFeed)]
    public void Pet_food_and_feed_send_no_stats_since_they_are_the_animals(int category)
    {
        Assert.Equal("null", InstanceStats.Json(category, new[] { 16f, 10f, 0f, 0f, 0f }, PotStew));
    }
}
