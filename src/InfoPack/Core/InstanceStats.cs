using System.Collections.Generic;
using System.Globalization;

namespace InfoPack.Core;

/// <summary>
/// One item's own stats, for the page. Since 1.2 a dish from a mixed pot, a cocktail and a few machine products carry
/// their own satiety, mood, energy, health and life (Data_Item.InstanceVD), and the game's bag shows those in place of
/// the table's (ItemValueDisplayHelper.GetEffectiveVD). Tooltips that only know the table's numbers use these instead.
/// </summary>
public static class InstanceStats
{
    private const int StatCount = 5;

    /// <summary>
    /// The five stats as a JSON array, or null when the item has none of its own. Like GetEffectiveVD, a stat the
    /// item's list is too short for comes from the table. Pet food and animal feed get null: their numbers are the
    /// animal's.
    /// </summary>
    public static string Json(int category, IReadOnlyList<float>? own, IReadOnlyList<float> table)
    {
        if (own is null || own.Count == 0 || ItemWiki.IsAnimalFood(category)) return "null";

        var values = new string[StatCount];

        for (var i = 0; i < StatCount; i++) values[i] = Number(i < own.Count ? own[i] : i < table.Count ? table[i] : 0f);

        return "[" + string.Join(",", values) + "]";
    }

    private static string Number(float value) => value.ToString("0.##", CultureInfo.InvariantCulture);
}
