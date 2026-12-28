namespace InfoPack.Core;

/// <summary>
/// One number for everything the list of home storages depends on: who the player is, the home map, the basket, and
/// each furniture's id, kind and map. The same number as last time means the same storages, so the game's search,
/// which looks up several tables for every furniture, is only run when something was built, moved or taken away.
/// </summary>
public struct FurnitureStamp
{
    private const ulong Start = 14695981039346656037;
    private const ulong Prime = 1099511628211;

    private ulong _value;

    public FurnitureStamp(long playerId, int homeMapId, int basketId)
    {
        _value = Start;
        Mix(playerId);
        Mix(homeMapId);
        Mix(basketId);
    }

    public void Add(long instanceId, int configId, int mapId)
    {
        Mix(instanceId);
        Mix(configId);
        Mix(mapId);
    }

    public readonly ulong Value => _value;

    private void Mix(long part)
    {
        unchecked
        {
            _value = (_value ^ (ulong)part) * Prime;
            // Multiplying only carries upward, so the high bits are folded back down.
            _value ^= _value >> 32;
        }
    }
}
