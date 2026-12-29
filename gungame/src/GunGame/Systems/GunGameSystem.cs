using System.Numerics;
using GunGame.Components;
using SampSharp.OpenMp.Core.Std.Chrono;

namespace GunGame.Systems;

/// <summary>
/// Every few kills gives you the next weapon. A kill with the knife sends the victim back one weapon. The first player
/// to get past the last weapon wins the round.
/// </summary>
public class GunGameSystem : ISystem
{
    private const int KillsPerLevel = 3;

    private static readonly Weapon[] Weapons =
    [
        Weapon.Colt45, Weapon.Silenced, Weapon.Tec9, Weapon.Uzi, Weapon.MP5, Weapon.Grenade, Weapon.Shotgun,
        Weapon.CombatShotgun, Weapon.Sawedoff, Weapon.Rifle, Weapon.AK47, Weapon.M4, Weapon.Sniper, Weapon.Deagle
    ];

    private static readonly (Vector3 Position, float Angle)[] Spawns =
    [
        (new Vector3(-1291.6622f, 2513.7566f, 87.0500f), 355.3697f),
        (new Vector3(-1303.8662f, 2527.4270f, 87.5878f), 358.6714f),
        (new Vector3(-1308.1099f, 2544.3853f, 87.7422f), 171.4412f),
        (new Vector3(-1321.0725f, 2526.1138f, 87.4379f), 183.3481f),
        (new Vector3(-1335.7893f, 2520.8984f, 87.0469f), 270.7455f),
        (new Vector3(-1298.5408f, 2547.2991f, 87.6747f), 356.4313f),
        (new Vector3(-1291.3345f, 2533.8853f, 87.7422f), 92.7705f),
        (new Vector3(-1288.5410f, 2528.5769f, 87.6331f), 183.0114f),
        (new Vector3(-1316.3402f, 2499.9949f, 87.0420f), 271.8305f)
    ];

    private static readonly Vector3 CameraPosition = new(-1251.1089f, 2551.7546f, 104.6863f);
    private static readonly Vector3 CameraLookAt = new(-1302.1554f, 2533.4226f, 93.8427f);

    private TextDraw _respawnHint = null!;
    private bool _roundOver;

    [Event]
    public void OnGameModeInit(IServerService server, IWorldService world)
    {
        server.SetGameModeText("Gun Game");
        server.ShowPlayerMarkers(PlayerMarkersMode.Off);
        server.AddPlayerClass(0, Spawns[0].Position, Spawns[0].Angle);

        _respawnHint = world.CreateTextDraw(new Vector2(320, 155), "~y~Press '~r~~k~~VEHICLE_ENTER_EXIT~~y~' to spawn!");
        _respawnHint.Alignment = TextDrawAlignment.Center;
        _respawnHint.BackColor = Color.Black;
        _respawnHint.Font = TextDrawFont.Normal;
        _respawnHint.LetterSize = new Vector2(0.55f, 1.5f);
        _respawnHint.ForeColor = Color.Red;
        _respawnHint.Outline = 0;
        _respawnHint.Proportional = true;
        _respawnHint.Shadow = 3;
    }

    [Event]
    public void OnPlayerConnect(Player player)
    {
        player.AddComponent<GunGameComponent>();
        player.Color = Color.Red;

        player.SendClientMessage(Color.Red, "Welcome to Gun Game! The rules are simple:");
        player.SendClientMessage("You start with a pistol. You advance to the next weapon by killing other players.");
        player.SendClientMessage("The last stage is the Desert Eagle! Get enough kills with it, and you win the round!");
        player.SendClientMessage("You also have a knife. Use it to demote other players!");
        player.SendClientMessage("Have fun, and let the games begin!");
    }

    [Event]
    public void OnPlayerRequestClass(Player player, Class selected)
    {
        player.Position = new Vector3(1958.3783f, 1343.1572f, 15.3746f);
        LookAtArena(player);
    }

    [Event]
    public void OnPlayerSpawn(GunGameComponent gunGame)
    {
        var player = gunGame.GetComponent<Player>()!;
        var (position, angle) = Spawns[Random.Shared.Next(Spawns.Length)];

        player.Position = position;
        player.Angle = angle;
        player.WorldBounds = new Vector4(-1274.2817f, -1358.5095f, 2575.6509f, 2472.3486f);
        player.PutCameraBehindPlayer();
        GiveWeapons(player, gunGame);

        gunGame.IsDead = false;
    }

    [Event]
    public void OnPlayerDeath(Player player, Player killer, Weapon reason, IWorldService world,
        IEntityManager entities, ITimerService timers)
    {
        world.SendDeathMessage(killer, player, reason);

        var victim = player.GetComponent<GunGameComponent>()!;
        victim.IsDead = true;

        player.ToggleSpectating(true);
        _respawnHint.Show(player);

        if (!killer)
        {
            LookAtArena(player);
            return;
        }

        player.SpectatePlayer(killer);

        if (_roundOver)
            return;

        if (reason == Weapon.Knife)
        {
            killer.GameText("~r~Humiliation!~n~~y~You demoted someone!", TimeSpan.FromMilliseconds(1650), GameTextStyle.Style6);
            player.GameText("~r~Humiliated~n~~y~You got demoted!", TimeSpan.FromMilliseconds(1650), GameTextStyle.Style6);
            victim.Level = Math.Max(victim.Level - 1, 0);
            victim.KillsAtLevel = 0;
        }

        AddKill(killer, world, entities, timers);
    }

    // Players take extra damage to keep the pace up, and even more for a headshot
    [Event]
    public void OnPlayerTakeDamage(Player player, Player from, float amount, Weapon weapon, BodyPart part)
    {
        player.Health -= amount * (part == BodyPart.Head ? 3 : 2);
    }

    [Event]
    public void OnPlayerUpdate(GunGameComponent gunGame, TimePoint now)
    {
        var player = gunGame.GetComponent<Player>()!;

        if (!gunGame.IsDead)
        {
            SwapInsteadOfFists(player, gunGame);
            return;
        }

        if (player.State != PlayerState.Spectating || _roundOver)
            return;

        player.GetKeys(out var keys, out _, out _);

        if (keys.HasFlag(Keys.SecondaryAttack))
        {
            _respawnHint.Hide(player);
            player.ToggleSpectating(false);
        }
    }

    private static void SwapInsteadOfFists(Player player, GunGameComponent gunGame)
    {
        if (player.Weapon != Weapon.None)
        {
            gunGame.HoldingPrimary = player.Weapon != Weapon.Knife;
            return;
        }

        player.SetArmedWeapon(gunGame.HoldingPrimary ? Weapon.Knife : Weapons[gunGame.Level]);
        gunGame.HoldingPrimary = !gunGame.HoldingPrimary;
    }

    private void AddKill(Player killer, IWorldService world, IEntityManager entities, ITimerService timers)
    {
        var gunGame = killer.GetComponent<GunGameComponent>()!;

        if (++gunGame.KillsAtLevel < KillsPerLevel)
        {
            killer.GameText($"~r~{KillsPerLevel - gunGame.KillsAtLevel}~y~ kills till level up!", TimeSpan.FromMilliseconds(1000), GameTextStyle.Style4);
            return;
        }

        gunGame.KillsAtLevel = 0;

        if (gunGame.Level == Weapons.Length - 1)
        {
            killer.Score++;
            EndRound(world, entities, timers);
            return;
        }

        gunGame.Level++;
        killer.Score = gunGame.Level;
        killer.GameText("~r~Player Killed!~n~~y~Advanced to the next tier!", TimeSpan.FromMilliseconds(1650), GameTextStyle.Style6);
        killer.ResetWeapons();
        GiveWeapons(killer, gunGame);
    }

    private void EndRound(IWorldService world, IEntityManager entities, ITimerService timers)
    {
        _roundOver = true;

        var top = entities.GetComponents<Player>()
            .OrderByDescending(p => p.Score)
            .Take(3)
            .Select((p, i) => $"~n~~y~{i + 1}. {p.Score:00} - {p.Name}");

        world.SendClientMessage(Color.Green, "The game has ended! A new round starts in 8 seconds.");
        world.GameText($"~r~The match ended!{string.Concat(top)}", TimeSpan.FromMilliseconds(7500), GameTextStyle.Style1);

        timers.Delay(_ => NewRound(entities), TimeSpan.FromSeconds(8));
    }

    private void NewRound(IEntityManager entities)
    {
        _roundOver = false;

        foreach (var gunGame in entities.GetComponents<GunGameComponent>())
        {
            var player = gunGame.GetComponent<Player>()!;

            gunGame.Level = 0;
            gunGame.KillsAtLevel = 0;
            player.Score = 0;
            player.ResetWeapons();

            if (player.State == PlayerState.Spectating)
            {
                _respawnHint.Hide(player);
                player.ToggleSpectating(false);
            }
            else if (player.IsAlive)
            {
                player.Spawn();
            }
        }
    }

    private static void GiveWeapons(Player player, GunGameComponent gunGame)
    {
        player.GiveWeapon(Weapon.Knife, 1);
        player.GiveWeapon(Weapons[gunGame.Level], 65535);
    }

    private static void LookAtArena(Player player)
    {
        player.CameraPosition = CameraPosition;
        player.SetCameraLookAt(CameraLookAt);
    }
}
