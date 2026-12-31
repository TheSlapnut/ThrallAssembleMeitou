using System.Numerics;
using Meitou.Modding;
using Meitou.Simulation;
using Meitou.Simulation.Factions;
using Meitou.Simulation.Items;
using Meitou.Simulation.Population;

namespace ThrallAssemble.Meitou;

/// <summary>
/// Meitou port of the ThrallAssemble RE_Kenshi plugin: a finished Thrall kit turns into an Assembled Thrall.
/// </summary>
public sealed class ThrallAssembleMod : IMod
{
    public void Initialize(ModContext c)
    {
        if (c.Data.Find(ThrallAssembleSystem.ThrallRecord) is null)
        {
            c.LogError($"record {ThrallAssembleSystem.ThrallRecord} is missing; is ThrallAssemble.mod enabled?");
            return;
        }

        c.AddSystem(
            "thrall-assemble",
            build => new ThrallAssembleSystem(
                build.Find<PopulationSystem>() ?? throw new InvalidOperationException("no population system in this world"),
                c.Log),
            SystemAnchor.End);
    }
}

/// <summary>
/// Looks for kits in two places, as the original does: the output of a bench a player character crafted at, and the inventory of a selected
/// player character. Each kit is used up only once its thrall has spawned, so a blocked spawn is tried again later. It keeps no gameplay state
/// of its own: the kits in the world are the state, so saving and loading need nothing extra.
/// </summary>
sealed class ThrallAssembleSystem(PopulationSystem population, Action<string> log) : ITickSystem
{
    public const string KitRecord = "10-ThrallAssemble.mod";
    public const string ThrallRecord = "12-ThrallAssemble.mod";

    /// <summary>
    /// Ticks between scans.
    /// </summary>
    const int ScanInterval = 10;

    /// <summary>
    /// The original ignores the squad and faction size limits.
    /// </summary>
    static readonly SpawnOptions Options = new(IgnoreCaps: true);

    /// <summary>
    /// Where to try, nearest first. The first is the original's fixed offset; the rest are for when that point is blocked.
    /// </summary>
    static readonly Vector2[] Offsets =
    [
        new(2, 0), new(-2, 0), new(0, 2), new(0, -2),
        new(4, 0), new(-4, 0), new(0, 4), new(0, -4),
        new(8, 0), new(-8, 0), new(0, 8), new(0, -8),
        new(16, 0), new(-16, 0), new(0, 16), new(0, -16),
    ];

    /// <summary>
    /// Whether the last scan could not place a thrall, so a blocked kit is logged once and not at every scan. Only for the log.
    /// </summary>
    bool _blocked;

    /// <summary>
    /// Serial step, where the engine allows spawning.
    /// </summary>
    public void SlowWorld(World world)
    {
        if (world.Tick % ScanInterval != 0) return;

        bool blocked = false;
        ScanBenches(world, ref blocked);
        ScanSelection(world, ref blocked);

        if (blocked && !_blocked) log("no free ground near a Thrall kit; it is kept and tried again");
        _blocked = blocked;
    }

    void ScanBenches(World world, ref bool blocked)
    {
        foreach (var bench in world.Machines.All)
        {
            if (bench.Craft is not { } craft) continue;
            if (craft.Done.Find(IsKit) is not { } kit) continue;

            // Only a player character's work: a town's own bench keeps its kits for sale.
            if (PlayerSquadOf(world, bench.Smith) is not { } squad) continue;

            if (!Spawn(world, squad, bench.Position))
            {
                blocked = true;
                continue;
            }

            if (kit.Quantity > 1) kit.Quantity--;
            else craft.Done.Remove(kit);
            world.Machines.Touch();
        }
    }

    void ScanSelection(World world, ref bool blocked)
    {
        foreach (var seat in world.Players.Seats)
        {
            // A copy: spawning may change the selection.
            foreach (var id in seat.Selection.ToArray())
            {
                if (PlayerSquadOf(world, id) is not { } squad) continue;
                if (!world.Characters.TryResolveNext(id, out int slot)) continue;
                if (world.Characters.Cold(slot)?.Inventory is not { } inventory) continue;
                if (inventory.All().FirstOrDefault(IsKit) is not { } kit) continue;

                if (Spawn(world, squad, world.Characters.Next[slot].Position)) inventory.RemoveOne(kit);
                else blocked = true;
            }
        }
    }

    bool Spawn(World world, int squad, Vector3 near)
    {
        foreach (var offset in Offsets)
        {
            var at = new Vector2(near.X, near.Z) + offset;
            if (population.SpawnIntoPlayerSquad(world, squad, ThrallRecord, at, Options).IsNone) continue;

            log($"assembled a thrall into squad {squad}");
            return true;
        }

        return false;
    }

    /// <summary>
    /// The squad of a living player character, or null for anyone else.
    /// </summary>
    static int? PlayerSquadOf(World world, CharacterId id)
    {
        if (id.IsNone || !world.Characters.TryResolveNext(id, out int slot)) return null;
        if (world.Characters.Cold(slot) is not { IsPlayer: true, DiedTick: < 0 } cold) return null;

        foreach (var faction in world.Players.Factions)
        {
            if (SquadManagement.PlayerSquads(world, faction).Exists(s => s.Id == cold.SquadId)) return cold.SquadId;
        }

        return null;
    }

    static bool IsKit(ItemInstance item) => item.Record == KitRecord;
}
