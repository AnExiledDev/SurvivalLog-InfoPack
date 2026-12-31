using System.Collections.Generic;
using ExiledToolkit.Kit;

namespace InfoPack.Core;

/// <summary>
/// The words the page script puts on screen. {0}, {1} and so on are filled in by the page: the brew
/// tier and how many tiers there are, the brew panel's score, tier names and where each tier starts, or a tooltip
/// line's number, time or name. The Chinese uses the game's words where it has them.
/// </summary>
public static class Texts
{
    public static readonly Phrase BrewQuality = new("Brew quality: {0} of {1}", "酿造品质：第 {0} 档，共 {1} 档");

    public static readonly Phrase ScrapOnly = new("Only useful as scrap", "只适合回收");

    public static readonly Phrase ScrapChip = new("Scrap", "回收");

    public static readonly Phrase BrewScore = new("Quality {0}. {1} needs {2}, {3} needs {4}", "品质 {0}。{1}需要 {2}，{3}需要 {4}");

    /// <summary>The breakdown's name for the player's bag when the game has none to give; the game's word.</summary>
    public static readonly Phrase Inventory = new("Inventory", "背包");

    /// <summary>The breakdown's name for the workbench drawer when the game has none to give.</summary>
    public static readonly Phrase WorkbenchDrawer = new("Workbench Drawer", "工作台抽屉");

    /// <summary>The breakdown's name for a storage the game has no name for; {0} is its number.</summary>
    public static readonly Phrase UnnamedStorage = new("Storage {0}", "储物家具 {0}");

    /// <summary>
    /// Each phrase under the key the page script reads it by. The key is also part of the name its translation is kept
    /// under, so a key that changes here changes in the translations files too.
    /// </summary>
    public static readonly IReadOnlyList<(string Key, Phrase Value)> Page = new (string, Phrase)[]
    {
        ("brew", BrewQuality),
        ("scrap", ScrapOnly),
        ("scrapChip", ScrapChip),
        ("brewScore", BrewScore),

        ("secEffects", new("Effects", "效果")),
        ("secFresh", new("Freshness", "保质期")),
        ("secHome", new("At home", "家中")),
        ("secUsedIn", new("Used in", "用途")),
        ("secGrow", new("How it grows", "种植")),
        ("secValue", new("Value", "价值")),
        ("secMadeFrom", new("Made from", "获取方式")),
        ("secBreaks", new("Breaks down into", "可分解为")),
        ("secFuel", new("Fuel", "燃料")),
        ("secFoundIn", new("Found in", "搜寻来源")),
        ("secPlaced", new("When placed", "摆放后")),
        ("secAbout", new("About", "描述")),

        ("statSatiety", new("Satiety", "饱腹")),
        ("statMood", new("Mood", "心态")),
        ("statEnergy", new("Energy", "精力")),
        ("statHealth", new("Health", "健康")),
        ("statLife", new("Life", "生命")),

        ("freshLeft", new("{0} left", "剩余 {0}")),
        ("freshBase", new("Keeps {0} when fresh", "新鲜时保质期 {0}")),
        ("freshRots", new("Rots into {0}", "腐烂成 {0}")),
        ("spoiled", new("Spoiled", "已腐败")),

        ("whereNone", new("None stored at home", "家中没有存放")),

        ("makeNow", new("can make {0} now", "现可制作 {0}")),
        ("useBench", new("Workbench", "工作台")),
        ("useCook", new("Cooking", "烹饪")),
        ("useCookTime", new("Cooking, {0}", "烹饪，{0}")),
        ("useBrew", new("Brewed alone, quality {0}", "单独酿造，品质 {0}")),
        ("useBrewMix", new("In a barrel: {0} satiety and {1} mood each, {2} for one bottle", "酒桶中：每个 {0} 饱腹、{1} 心态，{2} 个酿一瓶")),
        ("useBrewMood", new("In a barrel: {0} mood each, no satiety", "酒桶中：每个 {0} 心态，不加饱腹")),
        ("more", new("+{0} more", "另有 {0} 项")),

        ("growTime", new("Grows in", "生长时间")),
        ("growHarvest", new("Harvest within", "收获窗口")),
        ("growLight", new("Light needed", "光照需求")),
        ("lightLow", new("A little", "低")),
        ("lightMid", new("Some", "中")),
        ("lightHigh", new("A lot", "高")),
        ("growCold", new("Cold resistant", "抗寒")),
        ("growYield", new("Yields", "产出")),
        ("growSeed", new("Seed chance", "得到种子的概率")),

        ("valueTrade", new("Trade value", "交易价值")),
        ("valueWeight", new("Weight", "重量")),
        ("valuePerKg", new("Trade value per kg", "每千克交易价值")),
        ("satietyPerKg", new("Satiety per kg", "每千克饱腹")),

        ("makePlant", new("Harvest of {0}", "收获自 {0}")),
        ("makeShred", new("Shredding {0}", "粉碎 {0}")),

        ("fuelBurn", new("Burn value", "燃烧值")),
        ("fuelCook", new("Cooks for", "可烹饪")),
        ("fuelHeat", new("Heats for", "可取暖")),
        ("fuelPower", new("Runs a generator for", "可供发电机运转")),
        ("span", new("{0} - {1}", "{0} 至 {1}")),
        ("hintMore", new("{0}: more", "{0}：更多")),
        ("hintWhere", new("{0}: where", "{0}：存放位置")),

        ("wantWish", new("You're craving this", "正想吃这个")),
        ("wantAid", new("Relief request needs {0} more", "救助委托还需 {0} 个")),
        ("untried", new("Never tried", "从没尝过")),
        ("useRobot", new("Robot module, level {0}", "机器人模块，{0} 级")),
        ("useBait", new("Trap bait: {0}", "陷阱诱饵：{0}")),
        ("rate", new("-{0} per hour, empty in about {1}", "每小时 -{0}，约 {1} 后耗尽")),
        ("forecast", new("Food at home lasts you about {0}", "家中食物约够你吃 {0}")),

        ("dayShort", new("{0}d", "{0}天")),
        ("hourShort", new("{0}h", "{0}小时")),
        ("minuteShort", new("{0}m", "{0}分钟")),
        ("dayHour", new("{0}d {1}h", "{0}天{1}小时")),
        ("hourMinute", new("{0}h {1}m", "{0}小时{1}分钟")),
        ("kg", new("{0} kg", "{0} 千克")),
        ("g", new("{0} g", "{0} 克")),
        ("listComma", JoinTexts.ListComma),
    };
}
