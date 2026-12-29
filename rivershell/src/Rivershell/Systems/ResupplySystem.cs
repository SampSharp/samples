using Rivershell.Components;
using Rivershell.Data;
using SampSharp.OpenMp.Core.Std.Chrono;

namespace Rivershell.Systems;

/// <summary>Restores weapons, health and armour in the hut at the base of a team.</summary>
public class ResupplySystem(Teams teams) : ISystem
{
    [Event]
    public void OnPlayerUpdate(Player player, TimePoint now)
    {
        if (teams.Of(player) is not { } team || !player.IsAlive ||
            !player.IsInRangeOfPoint(2.5f, team.ResupplyPosition))
            return;

        var resupply = player.GetComponent<ResupplyComponent>() ?? player.AddComponent<ResupplyComponent>();

        if (DateTime.UtcNow < resupply.NextResupply)
            return;

        resupply.NextResupply = DateTime.UtcNow + Config.ResupplyDelay;

        player.ResetWeapons();
        player.GiveWeapon(Weapon.M4, 100);
        player.GiveWeapon(Weapon.MP5, 200);
        player.GiveWeapon(Weapon.Sniper, 10);
        player.Health = 100;
        player.Armour = 100;
        player.GameText("Resupplied", TimeSpan.FromMilliseconds(2000), GameTextStyle.Style5);
        player.PlaySound(1150);
    }
}
