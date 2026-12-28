using Xunit;

namespace InfoPack.Tests;

/// <summary>
/// The backpack, trade and shop pages each hold their state in one Vue app on #app. The game creates a page's frame
/// and sets its src before the page loads, and the app mounts after the page's markup is in. A poll that lands in
/// either gap must wait for the app instead of reporting the page as broken. The page reports each kind only once, so
/// a false report would hide a real one.
/// </summary>
public class VueMountTests
{
    private const string Backpack = "https://game/UI/BackpackUI/BackpackUI.html";

    [Fact]
    public void A_frame_still_on_about_blank_is_not_reported_and_is_patched_once_the_page_loads()
    {
        var page = RootPage.WithTooltipsOnScreen();

        page.Run($"var frame = gameFrame('{Backpack}', 'about:blank'); pollFor(10000)");
        var whileBlank = page.Text("diags().length");
        page.Run($"frame.contentDocument = pageDoc('{Backpack}'); mountApp(frame); pollFor(1000)");

        Assert.Equal(("0", "0", "true"), (whileBlank, page.Text("diags().length"), page.Text("frame.contentDocument.stateReads > 0")));
    }

    /// <summary>
    /// AetherStorage loads its own copies of these screens under other file names, into the frames the game made. The
    /// report names the patch that ran, so it shows each screen got its own and only once it had loaded.
    /// </summary>
    [Theory]
    [InlineData("Backpack", "backpack")]
    [InlineData("Trade", "trade")]
    public void A_screen_whose_file_another_mod_renamed_still_gets_its_own_patch(string frameId, string kind)
    {
        var page = RootPage.WithTooltipsOnScreen();
        var url = $"https://game/mods/cache/{frameId}.html";

        page.Run($"var frame = gameFrame('{url}', 'about:blank'); frame.id = '{frameId}'; pollFor(10000)");
        var whileBlank = page.Text("diags().length");
        page.Run($"frame.contentDocument = pageDoc('{url}'); pollFor(13000)");

        Assert.Equal(("0", "slmod|infopack|diag|" + kind + ": no Vue state"), (whileBlank, page.Text("diags().join(';')")));
    }

    [Fact]
    public void An_app_that_mounts_a_few_polls_after_the_page_loads_is_not_reported_and_gets_patched()
    {
        var page = RootPage.WithTooltipsOnScreen();

        page.Run($"var frame = gameFrame('{Backpack}', '{Backpack}'); pollFor(2000); mountApp(frame); pollFor(10000)");

        Assert.Equal(("0", "true"), (page.Text("diags().length"), page.Text("frame.contentDocument.stateReads > 0")));
    }

    /// <summary>A page that never mounts its app was reshaped by a game update; that still gets reported, once.</summary>
    [Theory]
    [InlineData(Backpack, "backpack")]
    [InlineData("https://game/UI/TradeUI/TradeUI.html", "trade")]
    [InlineData("https://game/UI/ShopUI/ShopUI.html", "shop")]
    public void A_page_whose_app_never_mounts_is_reported_once_after_a_few_seconds(string url, string kind)
    {
        var page = RootPage.WithTooltipsOnScreen();

        page.Run($"gameFrame('{url}', '{url}'); pollFor(3000)");
        var early = page.Text("diags().length");
        page.Run("pollFor(10000)");

        Assert.Equal(("0", "slmod|infopack|diag|" + kind + ": no Vue state"), (early, page.Text("diags().join(';')")));
    }
}
