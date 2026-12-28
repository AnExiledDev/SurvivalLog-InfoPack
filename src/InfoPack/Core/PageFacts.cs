using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using ExiledToolkit.Web;

namespace InfoPack.Core;

/// <summary>
/// The JSON the page script draws from. The facts are fixed for a loaded world (descriptions, which dish a recipe makes,
/// brew tiers, the scrap list, planning card badges) and only the pieces the player left on are worked out. The home
/// counts change as the player plays and go in their own message.
/// </summary>
public static class PageFacts
{
    /// <summary>
    /// {"desc":{id:text},"dish":{recipeId:itemId},"brew":{id:[rank,of]},"scrap":[id],
    /// "plan":{talentId:badge},"bait":{id:text},"robot":{id:level},"items":{id:[name,icon]},"wiki":{id:{...}},
    /// "furn":{name:icon},"ui":{key:text}}, with a key left out when its piece is off. "desc", "bait", "robot", "items",
    /// "wiki", "furn" and "ui" are always there, because every tooltip draws on them. "furn" has the picture of each
    /// furniture a "Found in" line names. "ui" holds the words the page adds, in the language the game shows.
    /// Keys are in ascending id order so the same tables always give the same text.
    /// </summary>
    public static string Build(GameTables tables, IGameText text, Features features)
    {
        var parts = new List<string>();
        var wiki = ItemWiki.Build(tables, text);

        parts.Add(Member("desc", TextObject(Descriptions(tables.Items, text))));

        if (features.CookingCodex) parts.Add(Member("dish", NumberObject(Dishes(tables.Cooking))));
        if (features.AlcoholQuality) parts.Add(Member("brew", BrewObject(BrewTiers.Map(tables.BrewProducts))));
        if (features.ScrapOnly) parts.Add(Member("scrap", "[" + string.Join(",", ScrapRule.ScrapOnly(tables).Select(Number)) + "]"));
        if (features.PlanningBadges) parts.Add(Member("plan", TextObject(PlanBadges.Map(tables.Talents, tables.BuffDurations))));

        parts.Add(Member("bait", TextObject(BaitKinds(tables.TrapBait, text))));
        parts.Add(Member("robot", NumberObject(new SortedDictionary<int, int>(tables.RobotModules.ToDictionary(pair => pair.Key, pair => pair.Value)))));
        parts.Add(Member("items", WikiJson.Items(tables, text, wiki)));
        parts.Add(Member("wiki", WikiJson.Wiki(wiki)));
        parts.Add(Member("furn", FurniturePictures(tables.LootFurniture, text, wiki)));
        parts.Add(Member("ui", Ui(text.IsChinese())));

        return "{" + string.Join(",", parts) + "}";
    }

    /// <summary>
    /// {name:icon} for the furniture the "Found in" lines name. They go by name, as those lines do: kinds that share a
    /// name share one line there, and the lowest id with a picture gives it.
    /// </summary>
    private static string FurniturePictures(IEnumerable<LootFurniture> furniture, IGameText text, IReadOnlyDictionary<int, WikiEntry> wiki)
    {
        var named = wiki.Values.SelectMany(entry => entry.FoundIn).Select(source => source.Furniture).ToHashSet();
        var pictures = new SortedDictionary<string, string>(System.StringComparer.Ordinal);

        foreach (var kind in furniture.Where(kind => kind.Icon.Length > 0).OrderBy(kind => kind.Id))
        {
            var name = text.FurnitureName(kind.Id)?.Trim();

            if (name != null && named.Contains(name)) pictures.TryAdd(name, kind.Icon);
        }

        return "{" + string.Join(",", pictures.Select(pair => Member(pair.Key, JsText.Literal(pair.Value)))) + "}";
    }

    /// <summary>{key:text} for every phrase the page script shows, in English or Chinese.</summary>
    public static string Ui(bool isChinese) =>
        "{" + string.Join(",", Texts.Page.Select(pair => Member(pair.Key, JsText.Literal(pair.Value.Pick(isChinese))))) + "}";

    /// <summary>{configId:count} in ascending id order, so equal counts always give equal text.</summary>
    public static string Counts(IReadOnlyDictionary<int, int> counts) =>
        NumberObject(new SortedDictionary<int, int>(counts.ToDictionary(pair => pair.Key, pair => pair.Value)));

    /// <summary>The kind of bait each bait item is, in the player's language. A kind the game has no text for is left out.</summary>
    public static SortedDictionary<int, string> BaitKinds(IReadOnlyDictionary<int, string> trapBait, IGameText text)
    {
        var kinds = new SortedDictionary<int, string>();
        var cache = new Dictionary<string, string?>();

        foreach (var pair in trapBait)
        {
            if (!cache.TryGetValue(pair.Value, out var kind)) cache[pair.Value] = kind = text.LocalText(pair.Value);

            if (!string.IsNullOrWhiteSpace(kind)) kinds[pair.Key] = kind.Trim();
        }

        return kinds;
    }

    /// <summary>The description of every item that has one: the cooking window and every tooltip's about line show it.</summary>
    public static SortedDictionary<int, string> Descriptions(IEnumerable<ItemRow> items, IGameText text)
    {
        var descriptions = new SortedDictionary<int, string>();

        foreach (var item in items)
        {
            var description = item.Id > 0 ? text.Description(item.Id) : null;

            if (!string.IsNullOrWhiteSpace(description)) descriptions[item.Id] = description.Trim();
        }

        return descriptions;
    }

    /// <summary>
    /// The dish each cooking recipe stands for: the normal result, or the next result the recipe names when it has no
    /// normal one. A recipe that names no result is left out.
    /// </summary>
    public static SortedDictionary<int, int> Dishes(IEnumerable<CookingRecipe> recipes)
    {
        var dishes = new SortedDictionary<int, int>();

        foreach (var recipe in recipes)
        {
            if (recipe.Id > 0 && recipe.Dish > 0) dishes[recipe.Id] = recipe.Dish;
        }

        return dishes;
    }

    private static string Member(string key, string value) => JsText.Literal(key) + ":" + value;

    private static string TextObject(SortedDictionary<int, string> values) =>
        "{" + string.Join(",", values.Select(pair => Key(pair.Key) + ":" + JsText.Literal(pair.Value))) + "}";

    private static string NumberObject(SortedDictionary<int, int> values) =>
        "{" + string.Join(",", values.Select(pair => Key(pair.Key) + ":" + Number(pair.Value))) + "}";

    private static string BrewObject(IReadOnlyDictionary<int, BrewTier> tiers)
    {
        var json = new StringBuilder("{");

        foreach (var pair in tiers.OrderBy(pair => pair.Key))
        {
            if (json.Length > 1) json.Append(',');

            json.Append(Key(pair.Key)).Append(":[").Append(Number(pair.Value.Rank)).Append(',').Append(Number(pair.Value.Of)).Append(']');
        }

        return json.Append('}').ToString();
    }

    private static string Key(int id) => "\"" + Number(id) + "\"";

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);
}
