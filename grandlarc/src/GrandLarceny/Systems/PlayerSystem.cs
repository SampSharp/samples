using GrandLarceny.Components;
using GrandLarceny.Data;
using SampSharp.OpenMp.Core.Std.Chrono;

namespace GrandLarceny.Systems;

public class PlayerSystem : ISystem
{
    [Event]
    public void OnPlayerConnect(Player player)
    {
        player.GameText("~w~Grand Larceny", TimeSpan.FromMilliseconds(3000), GameTextStyle.Style4);
        player.SendClientMessage("Welcome to {88AA88}G{FFFFFF}rand {88AA88}L{FFFFFF}arceny");
    }

    // Only players who have chosen a city have a CitizenComponent, so this is not called for others
    [Event]
    public void OnPlayerSpawn(CitizenComponent citizen)
    {
        var player = citizen.GetComponent<Player>()!;
        var spawn = SpawnLocations.Random(citizen.City);

        player.Interior = 0;
        player.ToggleClock(false);
        player.ResetMoney();
        player.GiveMoney(30000);
        player.GiveWeapon(Weapon.Colt45, 100);
        player.Position = spawn.Position;
        player.Angle = spawn.Angle;
    }

    [Event]
    public void OnPlayerDeath(Player player, Player killer, Weapon reason, IWorldService world)
    {
        world.SendDeathMessage(killer, player, reason);

        // The killer takes the money of the victim
        if (killer != null && player.Money > 0)
            killer.GiveMoney(player.Money);

        player.ResetMoney();
    }

    [Event]
    public void OnPlayerUpdate(Player player, TimePoint now)
    {
        if (player.Weapon == Weapon.Minigun)
            player.Kick();
    }
}
