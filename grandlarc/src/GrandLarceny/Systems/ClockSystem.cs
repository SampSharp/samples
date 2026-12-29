using System.Numerics;

namespace GrandLarceny.Systems;

/// <summary>Keeps the time in the game equal to the time of the server.</summary>
public class ClockSystem : ISystem
{
    private TextDraw? _clock;

    [Event]
    public void OnGameModeInit(IWorldService world)
    {
        _clock = world.CreateTextDraw(new Vector2(605, 25), "00:00");
        _clock.UseBox = false;
        _clock.Font = TextDrawFont.Pricedown;
        _clock.Shadow = 0;
        _clock.Outline = 2;
        _clock.BackColor = Color.Black;
        _clock.ForeColor = Color.White;
        _clock.Alignment = TextDrawAlignment.Right;
        _clock.LetterSize = new Vector2(0.5f, 1.5f);
    }

    [Timer(1000)]
    public void Tick(IServerService server, IEntityManager entities)
    {
        var now = DateTime.Now;

        _clock!.Text = now.ToString("HH:mm");
        server.SetWorldTime(now.Hour);

        foreach (var player in entities.GetComponents<Player>())
            player.SetTime(now.Hour, now.Minute);
    }

    [Event]
    public void OnPlayerSpawn(Player player) => _clock?.Show(player);

    [Event]
    public void OnPlayerDeath(Player player, Player killer, Weapon reason) => _clock?.Hide(player);
}
