using InfoPack.Core;
using Xunit;

namespace InfoPack.Tests;

/// <summary>Tooltip lines that put two values together, read in each game language.</summary>
public class TipJoinTests
{
    // 26 hours to grow, 5 hours 15 minutes to harvest, and a shelf found in two places.
    private const string Wheat = "{ grow: { t: 93600, h: 18900 }, found: [{ src: 'Shelf', at: ['Market', 'School'] }] }";

    private const string AllText = "function allText(node) { return [node.textContent].concat(node.children.map(allText)).join('|'); }";

    [Theory]
    [InlineData(false, "1d 2h", "5h 15m", "Market, School")]
    [InlineData(true, "1\u59292\u5c0f\u65f6", "5\u5c0f\u65f615\u5206\u949f", "Market\u3001School")]
    public void Times_and_places_join_the_way_the_game_language_does(bool isChinese, string growTime, string harvestTime, string places)
    {
        var page = RootPage.WithTooltipsOnScreen();

        page.Run("window.__slinfopack.setFeatures({ onScreen: true, tip: { modes: { grow: 'always', foundin: 'always' } } })");
        page.Run($"window.__slinfopack.setFacts({{ ui: {PageFacts.Ui(isChinese)}, items: {{ '5': ['Wheat'] }}, wiki: {{ '5': {Wheat} }} }})");
        page.Run("var row = tagged('Wheat'); row.setAttribute('data-slip-item', '5'); hover(row, 100, 100); wait(600)");
        page.Run(AllText);

        var text = page.Text("allText(ownTip())");

        Assert.Contains(growTime, text);
        Assert.Contains(harvestTime, text);
        Assert.Contains(places, text);
    }
}
