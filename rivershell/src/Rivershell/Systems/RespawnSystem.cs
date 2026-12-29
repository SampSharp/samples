using Rivershell.Components;
using Rivershell.Data;

namespace Rivershell.Systems;

/// <summary>Makes dead players watch their killer for a while before they play again.</summary>
public class RespawnSystem(Teams teams) : ISystem
{
    [Event]
    public void OnPlayerDeath(Player player, Player killer, Weapon reason)
    {
        player.DestroyComponents<RespawnComponent>();
        player.AddComponent<RespawnComponent>(killer, DateTime.UtcNow + Config.RespawnDelay);
    }

    [Event]
    public void OnPlayerSpawn(Player player)
    {
        var respawn = player.GetComponent<RespawnComponent>();

        if (respawn != null && DateTime.UtcNow < respawn.RespawnAt)
        {
            player.SendClientMessage(new Color(0xFF, 0xAA, 0xEE), "Waiting to respawn...");
            player.ToggleSpectating(true);
            return;
        }

        respawn?.Destroy();

        if (teams.Of(player) is not { } team)
            return;

        var enemy = teams.Enemy(team);
        player.GameText($"Defend the {team.Name}'s ~y~Reefer~n~~w~Capture the {enemy.Name}'s ~y~Reefer", TimeSpan.FromMilliseconds(6000), GameTextStyle.Style5);
        player.Color = team.Color;
        player.Health = 100;
        player.Armour = 100;
    }

    [Timer(500)]
    public void UpdateSpectators(IEntityManager entities)
    {
        foreach (var respawn in entities.GetComponents<RespawnComponent>())
        {
            var player = respawn.GetComponent<Player>()!;

            if (player.State != PlayerState.Spectating)
                continue;

            if (DateTime.UtcNow >= respawn.RespawnAt)
                player.ToggleSpectating(false); // Spawns the player again
            else
                Watch(player, respawn);
        }
    }

    private void Watch(Player player, RespawnComponent respawn)
    {
        var killer = respawn.Killer;

        if (killer is { IsComponentAlive: true, IsAlive: true })
        {
            var vehicle = killer.Vehicle;
            var view = vehicle != null ? SpectateView.Vehicle : SpectateView.Player;

            if (respawn.View == view)
                return;

            if (vehicle != null)
                player.SpectateVehicle(vehicle);
            else
                player.SpectatePlayer(killer);

            respawn.View = view;
        }
        else if (respawn.View != SpectateView.Base && teams.Of(player) is { } team)
        {
            player.CameraPosition = team.SpectatePosition;
            player.SetCameraLookAt(team.SpectateLookAt);
            respawn.View = SpectateView.Base;
        }
    }
}
