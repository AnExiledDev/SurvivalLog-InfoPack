using System.Collections.Generic;
using System.Linq;
using InfoPack.Core;

namespace InfoPack.Tests;

/// <summary>Plain-data stand-ins for the game's tables and text, so the rules run with no game in sight.</summary>
internal static class Rows
{
    public const int Food = 1;
    public const int Weapon = 2;
    public const int Electrical = 4;
    public const int DailyGoods = 5;
    public const int Material = 9;

    /// <summary>A shreddable material with no other use: the shape every scrap item has.</summary>
    public static ItemRow Junk(int id, int tradeValue = 1) =>
        new(id, Material, tradeValue, IsShreddable: true, IsEdible: false, IsUsable: false, IsBurnable: false, CanBrew: false, IsSeed: false, IsTrap: false, PlacesFurniture: false, Stats: new float[5]);

    /// <summary>A plain item the scrap rule never marks.</summary>
    public static ItemRow Plain(int id, int category = Material, int tradeValue = 1, params float[] stats) =>
        Junk(id, tradeValue) with { Category = category, IsShreddable = false, Stats = stats.Length == 0 ? new float[5] : stats };

    public static ItemRow Edible(int id, params float[] stats) => Plain(id, Food, 1, stats) with { IsEdible = true };

    public static GameTables Tables(
        IEnumerable<ItemRow> items,
        IEnumerable<ProductionRecipe>? production = null,
        IEnumerable<CookingRecipe>? cooking = null,
        IEnumerable<IReadOnlyList<int>>? brewProducts = null,
        IReadOnlyDictionary<int, IReadOnlyList<Yield>>? shredYields = null,
        IEnumerable<TalentRow>? talents = null,
        IReadOnlyDictionary<int, float>? buffDurations = null,
        IEnumerable<PlantRow>? plants = null,
        IEnumerable<LootFurniture>? lootFurniture = null,
        IReadOnlyDictionary<int, IReadOnlyList<int>>? lootGroups = null,
        IEnumerable<Placement>? placements = null) =>
        new(
            new List<ItemRow>(items),
            new List<ProductionRecipe>(production ?? new ProductionRecipe[0]),
            new List<CookingRecipe>(cooking ?? new CookingRecipe[0]),
            new List<IReadOnlyList<int>>(brewProducts ?? new IReadOnlyList<int>[0]),
            shredYields ?? new Dictionary<int, IReadOnlyList<Yield>>(),
            new List<TalentRow>(talents ?? new TalentRow[0]),
            buffDurations ?? new Dictionary<int, float>(),
            (plants ?? new PlantRow[0]).ToDictionary(plant => plant.Id),
            new List<LootFurniture>(lootFurniture ?? new LootFurniture[0]),
            lootGroups ?? new Dictionary<int, IReadOnlyList<int>>(),
            new List<Placement>(placements ?? new Placement[0]));

    public static CookingRecipe Recipe(int id, int normal, int good = 0, int perfect = 0, int fail = 0, params int[] ingredients) =>
        new(id, ingredients, normal, good, perfect, fail);

    /// <summary>A workbench recipe the game lists, making product out of one unit per material id.</summary>
    public static ProductionRecipe Bench(int product, params int[] materials) => new(materials, IsShredOnly: false, product);
}

internal sealed class FakeText : IGameText
{
    private readonly Dictionary<int, string> _descriptions = new();
    private readonly Dictionary<int, string> _itemNames = new();
    private readonly Dictionary<int, string> _furnitureNames = new();
    private readonly Dictionary<int, string> _placeNames = new();
    private readonly Dictionary<int, PlacedLine[]> _placed = new();
    private readonly Dictionary<string, string> _localTexts = new();

    public FakeText Describes(int itemId, string description)
    {
        _descriptions[itemId] = description;

        return this;
    }

    public FakeText Names(int itemId, string name)
    {
        _itemNames[itemId] = name;

        return this;
    }

    public FakeText Places(int itemId, params PlacedLine[] lines)
    {
        _placed[itemId] = lines;

        return this;
    }

    public FakeText NamesFurniture(int furnitureId, string name)
    {
        _furnitureNames[furnitureId] = name;

        return this;
    }

    public FakeText Localises(string key, string text)
    {
        _localTexts[key] = text;

        return this;
    }

    public FakeText NamesPlace(int placeId, string name)
    {
        _placeNames[placeId] = name;

        return this;
    }

    public string? Description(int itemId) => _descriptions.TryGetValue(itemId, out var description) ? description : null;

    public string? ItemName(int itemId) => _itemNames.TryGetValue(itemId, out var name) ? name : null;

    public IReadOnlyList<PlacedLine> Placed(int itemId) => _placed.TryGetValue(itemId, out var lines) ? lines : System.Array.Empty<PlacedLine>();

    public string? FurnitureName(int furnitureId) => _furnitureNames.TryGetValue(furnitureId, out var name) ? name : null;

    public string? PlaceName(int placeId) => _placeNames.TryGetValue(placeId, out var name) ? name : null;

    public string? LocalText(string key) => _localTexts.TryGetValue(key, out var text) ? text : null;

    public bool Chinese { get; init; }

    public bool IsChinese() => Chinese;
}
