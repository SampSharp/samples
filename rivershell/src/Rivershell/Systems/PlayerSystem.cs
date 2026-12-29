using System.Numerics;
using Rivershell.Data;

namespace Rivershell.Systems;

public class PlayerSystem(Teams teams) : ISystem
{
    [Event]
    public void OnPlayerConnect(Player player)
    {
        player.GameText("~r~SA-MP: ~w~Rivershell", TimeSpan.FromMilliseconds(2000), GameTextStyle.Style5);
        player.Color = new Color(0x88, 0x88, 0x88);
        player.WorldBounds = new Vector4(2500, 1850, 631.2963f, -454.9898f);
    }

    [Event]
    public void OnPlayerRequestClass(Player player, Class selected)
    {
        var position = new Vector3(1984.4445f, 157.9501f, 55.9384f);

        player.Position = position;
        player.Angle = 0;
        player.CameraPosition = position with { Y = 160.9501f };
        player.SetCameraLookAt(position);
        player.Team = selected.Team;

        if (teams.Of(player) is { } team)
            player.GameText(team.Name, TimeSpan.FromMilliseconds(1000), GameTextStyle.Style5);
    }

    [Event]
    public void OnPlayerDeath(Player player, Player killer, Weapon reason, IWorldService world)
    {
        world.SendDeathMessage(killer, player, reason);

        if (killer != null && killer.Team != player.Team)
            killer.Score++;
    }
}
