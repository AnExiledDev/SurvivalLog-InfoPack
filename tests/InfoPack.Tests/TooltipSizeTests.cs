using Xunit;

namespace InfoPack.Tests;

/// <summary>
/// Measuring a tooltip makes the browser lay the whole page out on the spot. The game moves its tooltip on every mouse
/// move, so a move must not measure it, while anything that can change its size must.
/// </summary>
public class TooltipSizeTests
{
    private const string Backpack = "https://game/UI/BackpackUI/BackpackUI.html";

    [Fact]
    public void Moving_the_mouse_over_an_item_places_the_tooltip_without_measuring_it_again()
    {
        var page = Hovering();

        page.Run("tip.measures = 0; for (var x = 100; x < 200; x += 10) { tip.move(x, 1000); deliver(); nextFrame(); }");

        // Beside the cursor, and flipped above it since 300 does not fit under 1000.
        Assert.Equal(("0", "205px", "685px"), (page.Text("tip.measures"), page.Text("tip.style.left"), page.Text("tip.style.top")));
    }

    [Fact]
    public void New_content_is_measured_again()
    {
        var page = Hovering();

        page.Run("tip.size.height = 500; tip.show(1101); deliver(); tip.move(100, 1000); deliver(); nextFrame()");

        Assert.Equal("485px", page.Text("tip.style.top"));
    }

    /// <summary>The same item on another slot can have more of the game's lines while our block stays the same.</summary>
    [Fact]
    public void A_change_to_the_games_lines_is_measured_again_even_when_it_comes_late_in_a_frame()
    {
        var page = Hovering();

        page.Run("tip.move(100, 1000); deliver(); tip.size.height = 500; mutated(tip.children[0]); deliver(); nextFrame()");

        Assert.Equal("485px", page.Text("tip.style.top"));
    }

    [Fact]
    public void A_poll_measures_again_for_a_window_that_changed_size()
    {
        var page = Hovering();

        page.Run("tip.frame.contentWindow.innerHeight = 1400; poll(); tip.move(100, 1000); deliver(); nextFrame()");

        Assert.Equal("1015px", page.Text("tip.style.top"));
    }

    /// <summary>With no block of ours the tooltip narrows near the window's edge, so its size depends on where it is.</summary>
    [Fact]
    public void A_tooltip_without_our_block_is_measured_on_every_move()
    {
        var page = Hovering();

        page.Run("tip.show(9999); deliver(); nextFrame(); tip.size.height = 500; tip.move(100, 1000); deliver(); nextFrame()");

        Assert.Equal(("0", "485px"), (page.Text("tip.className.indexOf('slip-host') >= 0 ? 1 : 0"), page.Text("tip.style.top")));
    }

    [Fact]
    public void Going_back_to_an_item_puts_its_finished_block_back()
    {
        var page = Hovering();

        page.Run("var first = tip.lastElementChild; tip.show(1101); deliver(); nextFrame(); var second = tip.lastElementChild; tip.show(1100); deliver(); nextFrame()");

        Assert.Equal(("true", "false", "true"), (page.Text("tip.lastElementChild === first"), page.Text("first === second"), page.Text("textOf(tip).indexOf('apple facts') >= 0 && textOf(tip).indexOf('bread facts') < 0")));
    }

    /// <summary>The class is what gives a tooltip our look, so it has to follow the block.</summary>
    [Fact]
    public void The_tooltip_has_our_look_only_while_our_block_is_in_it()
    {
        var page = Hovering();
        var with = page.Text("tip.classList.contains('slip-host')");

        page.Run("tip.show(9999); deliver(); nextFrame()");

        Assert.Equal(("true", "false"), (with, page.Text("tip.classList.contains('slip-host')")));
    }

    private static RootPage Hovering()
    {
        var page = RootPage.WithTooltipsOnScreen();

        page.Run("window.__slinfopack.setFeatures({ onScreen: true, tip: { modes: { about: 'always' } } })");
        page.Run("window.__slinfopack.setFacts({ items: {}, wiki: { 1100: {}, 1101: {} }, desc: { 1100: 'apple facts', 1101: 'bread facts' } })");
        page.Run($"var tip = measuredTip('{Backpack}'); tip.show(1100); poll(); deliver(); nextFrame(); tip.move(90, 1000); deliver(); nextFrame()");

        return page;
    }
}
