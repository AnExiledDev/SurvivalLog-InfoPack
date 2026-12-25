using Xunit;

namespace InfoPack.Tests;

/// <summary>
/// Info Pack redraws a game tooltip when something changes it. The browser hands those changes over before it does
/// anything else, so if another script answers every redraw with a change of its own, redrawing each time never ends:
/// the game keeps running but its whole UI is frozen.
/// </summary>
public class TooltipWatchTests
{
    private const string Backpack = "https://game/UI/BackpackUI/BackpackUI.html";

    [Fact]
    public void Another_script_that_keeps_changing_the_tooltip_does_not_freeze_the_page()
    {
        var page = Hovering(1100);

        page.Run("rivalLine(tip)");

        Assert.Equal("true", page.Text("deliver()"));
    }

    [Fact]
    public void While_another_script_keeps_changing_the_tooltip_it_is_redrawn_at_most_twice_a_frame()
    {
        var page = Hovering(1100);

        page.Run("rivalLine(tip); deliver(); nextFrame(); tip.reads = 0; for (var i = 0; i < 10; i++) nextFrame()");

        Assert.Equal("true", page.Text("tip.reads >= 10 && tip.reads <= 20"));
    }

    /// <summary>The redraw comes before the browser draws, so the last item's facts are never seen on the new one.</summary>
    [Fact]
    public void A_new_item_is_redrawn_at_once()
    {
        var page = Hovering(1100);

        page.Run("nextFrame(); tip.show(1101); deliver()");

        Assert.Equal(("false", "true"), (page.Text("textOf(tip).indexOf('apple facts') >= 0"), page.Text("textOf(tip).indexOf('bread facts') >= 0")));
    }

    [Fact]
    public void A_second_change_in_the_same_frame_is_drawn_on_the_next_one()
    {
        var page = Hovering(1100);

        page.Run("nextFrame(); tip.show(1101); deliver(); tip.show(1100); deliver(); nextFrame()");

        Assert.Equal(("true", "false"), (page.Text("textOf(tip).indexOf('apple facts') >= 0"), page.Text("textOf(tip).indexOf('bread facts') >= 0")));
    }

    /// <summary>
    /// The game moves its tooltip in a frame callback that runs after ours. If that waited for the next frame, a tall
    /// tooltip would be drawn off screen for as long as the mouse moves.
    /// </summary>
    [Fact]
    public void A_change_from_the_games_own_frame_callback_is_drawn_in_that_frame_even_after_a_late_redraw()
    {
        var page = Hovering(1100);

        page.Run("nextFrame(); tip.show(1101); deliver(); tip.show(1101); deliver(); frameQueue.push(function () { tip.show(1100); }); nextFrame()");

        Assert.Equal(("true", "false"), (page.Text("textOf(tip).indexOf('apple facts') >= 0"), page.Text("textOf(tip).indexOf('bread facts') >= 0")));
    }

    /// <summary>A tooltip nobody touches costs nothing: our own redraw must not lead to another one.</summary>
    [Fact]
    public void A_redraw_does_not_cause_another()
    {
        var page = Hovering(1100);

        page.Run("nextFrame(); tip.reads = 0; tip.show(1101); deliver(); for (var i = 0; i < 10; i++) nextFrame()");

        Assert.Equal("1", page.Text("tip.reads"));
    }

    private static RootPage Hovering(int configId)
    {
        var page = RootPage.WithTooltipsOnScreen();

        page.Run("window.__slinfopack.setFeatures({ tip: { modes: { about: 'always' } } })");
        page.Run("window.__slinfopack.setFacts({ items: {}, wiki: { 1100: {}, 1101: {} }, desc: { 1100: 'apple facts', 1101: 'bread facts' } })");
        page.Run($"var tip = backpackTip('{Backpack}'); tip.show({configId}); poll()");

        return page;
    }
}
