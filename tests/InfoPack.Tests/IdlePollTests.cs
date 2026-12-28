using Xunit;

namespace InfoPack.Tests;

/// <summary>
/// The page looks at every open screen four times a second. A bag of items that has not changed must not have every
/// cell gone over each time, and a closed screen must not be worked on at all.
/// </summary>
public class IdlePollTests
{
    private const string Backpack = "https://game/UI/BackpackUI/BackpackUI.html";

    [Fact]
    public void A_bag_that_does_not_change_is_marked_once()
    {
        var page = Bag();

        page.Run("pollFor(5000)");

        Assert.Equal(("1", "1,0"), (page.Text("grid.searches"), page.Text("grid.marks()")));
    }

    [Fact]
    public void New_items_are_marked_on_the_next_poll()
    {
        var page = Bag();

        page.Run("grid.put([1101, 1100]); poll()");

        Assert.Equal("0,1", page.Text("grid.marks()"));
    }

    [Fact]
    public void New_data_from_the_plugin_marks_the_bag_again()
    {
        var page = Bag();

        page.Run("window.__slinfopack.setFacts({ scrap: [1100, 1101] }); poll()");

        Assert.Equal("1,1", page.Text("grid.marks()"));
    }

    [Fact]
    public void A_cell_the_game_made_again_gets_its_mark_back()
    {
        var page = Bag();

        page.Run("grid.children[0].remove(); var last = grid.children[0]; last.remove(); grid.cell(); grid.appendChild(last); deliver(); poll()");

        Assert.Equal("1,0", page.Text("grid.marks()"));
    }

    [Fact]
    public void A_closed_screen_is_left_alone_until_it_opens_again()
    {
        var page = Bag();

        page.Run("grid.frame.style.display = 'none'; grid.put([1101, 1100]); pollFor(5000)");
        var closed = page.Text("grid.marks()");
        page.Run("grid.frame.style.display = 'block'; poll()");

        Assert.Equal(("1,0", "0,1"), (closed, page.Text("grid.marks()")));
    }

    /// <summary>The game loads a screen hidden, so waiting for it to show would draw it a moment late the first time.</summary>
    [Fact]
    public void A_screen_loaded_hidden_is_ready_before_it_first_shows()
    {
        var page = RootPage.WithTooltipsOnScreen();

        page.Run($"window.__slinfopack.setFeatures({{ scrap: true }}); window.__slinfopack.setFacts({{ scrap: [1100] }}); var grid = bagGrid('{Backpack}', [1100, 1101]); grid.frame.style.display = 'none'; poll()");

        Assert.Equal("1,0", page.Text("grid.marks()"));
    }

    /// <summary>The browser keeps a frame's window when its empty first page gives way to the real one, but not the listeners.</summary>
    [Fact]
    public void The_cursor_is_followed_on_the_real_page_after_the_frames_empty_one()
    {
        var page = RootPage.WithTooltipsOnScreen();

        page.Run($"var frame = gameFrame('{Backpack}', 'about:blank'); frame.contentDocument.body = document.body; poll(); frame.contentDocument = pageDoc('{Backpack}'); frame.contentDocument.body = document.body; poll(); moveCursor(frame, 40, 50)");

        Assert.Equal("40", page.Text("frame.contentWindow.__slipPointer.x"));
    }

    private static RootPage Bag()
    {
        var page = RootPage.WithTooltipsOnScreen();

        page.Run($"window.__slinfopack.setFeatures({{ scrap: true }}); window.__slinfopack.setFacts({{ scrap: [1100] }}); var grid = bagGrid('{Backpack}', [1100, 1101]); poll()");

        return page;
    }
}
