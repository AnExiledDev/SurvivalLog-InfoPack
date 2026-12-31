using Xunit;

namespace InfoPack.Tests;

/// <summary>The rows of a tooltip in page.js, run in Jint on a fake root page (TaggedFake.js) through a tagged row.</summary>
public class TipRowsTests
{
    private const string AllSections = "{ order: ['home', 'madefrom', 'foundin'], modes: { home: 'detail', madefrom: 'detail', foundin: 'detail' }, detailKey: 'Shift', whereKey: 'Ctrl' }";

    /// <summary>A plank made from 2 nails and 3 logs, found in a shed (which has a picture) and a barn (which has none).</summary>
    private static RootPage Planks(string counts, bool hasCounts = true)
    {
        var page = RootPage.WithTooltipsOnScreen();
        page.Run("var ip = window.__slinfopack; ip.setFeatures({ counts: " + (hasCounts ? "true" : "false") + ", tip: " + AllSections + " });");
        page.Run(@"ip.setFacts({ items: { 1: ['Plank', 'plank.png'], 2: ['Nail', 'nail.png'], 3: ['Log', 'log.png'] }, furn: { Shed: 'shed.png' },
            wiki: { 1: { make: [{ k: 'bench', need: [[2, 2], [3, 3]] }], found: [{ src: 'Shed', at: ['Farm'] }, { src: 'Barn', at: ['Farm'] }] } } })");
        page.Run("ip.setCounts(" + counts + ")");
        page.Run("var row = tagged('Plank'); row.setAttribute('data-slip-item', '1'); hover(row, 100, 100); wait(600)");
        page.Run(@"function all(el, name) { return (el.className.split(' ').indexOf(name) >= 0 ? [el] : []).concat.apply(el.className.split(' ').indexOf(name) >= 0 ? [el] : [], el.children.map(function (c) { return all(c, name); })); }
            function texts(name) { return all(ownTip(), name).map(textOf).join('|'); }");

        return page;
    }

    [Fact]
    public void Each_material_says_how_many_are_at_home_out_of_how_many_it_takes_and_stands_out_when_short()
    {
        var page = Planks("{ 1: 4, 2: 5, 3: 1 }");
        page.Run("ip.setKeys({ detail: true, where: false }); poll(); wait(50)");

        Assert.Equal("Nail5/2|Log1/3", page.Text("texts('slip-item')"));
        Assert.Equal("5/2", page.Text("all(ownTip(), 'slip-item')[0].children.filter(function (c) { return c.className === 'slip-good'; }).map(textOf).join()"));
        Assert.Equal("1/3", page.Text("texts('slip-amber')"));
    }

    [Fact]
    public void What_a_furniture_does_waits_for_the_detail_key()
    {
        var page = Planks("{}");
        page.Run("ip.setFeatures({ counts: false, tip: { order: ['placed'], modes: { placed: 'detail' }, detailKey: 'Shift', whereKey: 'Ctrl' } })");
        page.Run("ip.setFacts({ items: { 1: ['Rug', 'rug.png'] }, furn: {}, wiki: { 1: { placed: [['Size', 'Small'], ['Do Yoga', 'Morale +12']] } } })");
        page.Run("poll(); wait(50)");

        Assert.Equal("", page.Text("texts('slip-pair')"));

        page.Run("ip.setKeys({ detail: true, where: false }); poll(); wait(50)");

        Assert.Equal(("When placed", "SizeSmall|Do YogaMorale +12"), (page.Text("texts('slip-h')"), page.Text("texts('slip-pair')")));
    }

    [Fact]
    public void Without_home_counts_each_material_says_only_how_many_it_takes()
    {
        var page = Planks("{ 2: 5, 3: 1 }", hasCounts: false);
        page.Run("ip.setKeys({ detail: true, where: false }); poll(); wait(50)");

        Assert.Equal("Nailx2|Logx3", page.Text("texts('slip-item')"));
        Assert.Equal("", page.Text("texts('slip-amber')"));
    }

    [Fact]
    public void The_At_home_heading_carries_the_count_and_the_storages_are_listed_only_while_the_where_key_is_held()
    {
        var page = Planks("{ 1: 4 }");
        page.Run("ip.setWhere(1, [['Fridge', 3], ['Shelf', 1]]); ip.setKeys({ detail: true, where: false }); poll(); wait(50)");

        Assert.Equal(("At home4", ""), (page.Text("texts('slip-h').split('|')[0]"), page.Text("texts('slip-pair')")));

        page.Run("ip.setKeys({ detail: true, where: true }); poll(); wait(50)");

        Assert.Equal("Fridge3|Shelf1", page.Text("texts('slip-pair')"));
    }

    [Fact]
    public void Furniture_is_shown_with_its_picture_and_one_without_keeps_an_empty_square()
    {
        var page = Planks("{}");
        page.Run("ip.setKeys({ detail: true, where: false }); poll(); wait(50)");

        Assert.Equal("shed.png,none", page.Text("all(ownTip(), 'slip-place').map(function (r) { return r.children[0].src || 'none'; }).join()"));
    }
}
