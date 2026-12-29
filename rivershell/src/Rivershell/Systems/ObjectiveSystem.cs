using Rivershell.Components;
using Rivershell.Data;

namespace Rivershell.Systems;

/// <summary>Capture the boat of the enemy and bring it to your base.</summary>
public class ObjectiveSystem(Teams teams) : ISystem
{
    private bool _roundOver;

    [Event]
    public void OnPlayerStateChange(Player player, PlayerState newState, PlayerState oldState)
    {
        if (teams.Of(player) is not { } team)
            return;

        if (newState == PlayerState.Driving && IsTargetBoat(player.Vehicle, team))
        {
            player.Color = new Color(0xE2, 0xC0, 0x63);
            player.GameText("~w~Take the ~y~boat ~w~back to the ~r~spawn!", TimeSpan.FromMilliseconds(3000), GameTextStyle.Style5);
            player.SetCheckpoint(team.Target, 10);
        }
        else if (newState == PlayerState.OnFoot)
        {
            player.Color = team.Color;
            player.DisableCheckpoint();
        }
    }

    [Event]
    public void OnPlayerEnterCheckpoint(Player player, IWorldService world, IEntityManager entities,
        ITimerService timers)
    {
        var vehicle = player.Vehicle;

        if (_roundOver || teams.Of(player) is not { } team || !IsTargetBoat(vehicle, team))
            return;

        team.Captures++;
        player.Score += 5;

        if (team.Captures < Config.CapturesToWin)
        {
            world.GameText($"{team.Name} captured the ~y~boat!", TimeSpan.FromMilliseconds(3000), GameTextStyle.Style5);
            vehicle!.Respawn();
            return;
        }

        _roundOver = true;
        world.GameText($"{team.Name} wins!", TimeSpan.FromMilliseconds(3000), GameTextStyle.Style5);

        foreach (var other in entities.GetComponents<Player>())
            other.PlaySound(1185);

        timers.Delay(_ => NewRound(entities), TimeSpan.FromSeconds(6));
    }

    private void NewRound(IEntityManager entities)
    {
        _roundOver = false;

        teams.Blue.Captures = 0;
        teams.Green.Captures = 0;

        foreach (var boat in entities.GetComponents<TargetBoatComponent>())
            boat.GetComponent<Vehicle>()!.Respawn();

        foreach (var player in entities.GetComponents<Player>())
        {
            player.PlaySound(1186);
            player.DisableCheckpoint();
            player.Score = 0;

            if (player.IsAlive)
                player.Spawn();
        }
    }

    private static bool IsTargetBoat(Vehicle? vehicle, Team team)
    {
        return vehicle?.GetComponent<TargetBoatComponent>()?.TeamId == team.Id;
    }
}
