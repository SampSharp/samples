using System.Numerics;
using SimpleTdm.Data;

namespace SimpleTdm.Systems;

/// <summary>Two teams fight on a map. When the time is up, the next map starts and the teams are shuffled.</summary>
public class MatchSystem : ISystem
{
    private const int MapSeconds = 300;
    private const int KillReward = 3500;

    private TextDraw? _timer;
    private int _map;
    private int _secondsLeft = MapSeconds;

    [Event]
    public void OnGameModeInit(IServerService server, IWorldService world)
    {
        server.SetGameModeText("Simple TDM");
        server.EnableStuntBonus(false);
        server.UsePlayerPedAnims();
        server.SetWorldTime(12);
        world.SetWeather(0);
        server.AddPlayerClass(287, new Vector3(2296.5663f, 2451.6270f, 10.8203f), 87.8270f);

        _timer = world.CreateTextDraw(new Vector2(559, 28), MapSeconds.ToString());
        _timer.LetterSize = new Vector2(0.4f, 1.6f);
        _timer.ForeColor = Color.White;
        _timer.BackColor = Color.Black;
        _timer.Font = TextDrawFont.Normal;
        _timer.Shadow = 0;
        _timer.Outline = 1;
        _timer.Proportional = true;
    }

    [Event]
    public void OnPlayerConnect(Player player)
    {
        player.Team = Team.None;
        player.SendClientMessage("Welcome to Simple TDM. Type /help for the commands.");
        _timer?.Show(player);
    }

    [Event]
    public void OnPlayerRequestClass(Player player, Class selected)
    {
        var position = new Vector3(2296.5662f, 2451.6270f, 10.8202f);

        player.Position = position;
        player.Angle = 87.8271f;
        player.CameraPosition = new Vector3(2293.3640f, 2451.7341f, 12.8202f);
        player.SetCameraLookAt(position);
    }

    [Event]
    public void OnPlayerSpawn(Player player)
    {
        if (player.Team == Team.None)
            player.Team = Team.Random();

        var map = Map.All[_map];
        var blue = player.Team == Team.Blue;

        player.Interior = map.Interior;
        player.Position = blue ? map.BlueSpawn : map.RedSpawn;
        player.Skin = blue ? 285 : 287;
        player.Color = blue ? new Color(0x00, 0x00, 0xBB) : new Color(0xAA, 0x33, 0x33);
        player.GiveWeapon(Weapon.Colt45, 300);
        player.GiveWeapon(Weapon.Shotgun, 250);
    }

    [Event]
    public void OnPlayerDeath(Player player, Player killer, Weapon reason, IWorldService world)
    {
        world.SendDeathMessage(killer, player, reason);

        if (killer)
        {
            killer.GiveMoney(KillReward);
            killer.SendClientMessage($"You killed someone, you got ${KillReward}.");
        }
    }

    [Timer(1000)]
    public void Tick(IWorldService world, IEntityManager entities)
    {
        if (--_secondsLeft <= 0)
            NextMap(world, entities);

        _timer!.Text = _secondsLeft.ToString();
    }

    private void NextMap(IWorldService world, IEntityManager entities)
    {
        _map = (_map + 1) % Map.All.Length;
        _secondsLeft = MapSeconds;
        world.SendClientMessage($"Starting a new map: {Map.All[_map].Name}");

        foreach (var player in entities.GetComponents<Player>())
        {
            // Players who are still in class selection join the new map when they spawn
            if (!player.IsAlive)
                continue;

            player.Team = Team.Random();
            player.Spawn();
        }
    }
}
