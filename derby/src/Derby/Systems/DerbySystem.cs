using Derby.Data;

namespace Derby.Systems;

/// <summary>Stay on the platforms in your vehicle. Fall off and you explode.</summary>
/// <remarks>
/// The vehicle of a player is a child of the player entity. It is found through the player, and it is destroyed along
/// with the player when they leave the server.
/// </remarks>
public class DerbySystem : ISystem
{
    private const float MinimumHeight = 98.8186f;

    private static readonly (VehicleModelType Model, string Name)[] Vehicles =
    [
        ((VehicleModelType)423, "Mr. Whoopee"), ((VehicleModelType)424, "BF Injection"), ((VehicleModelType)431, "Bus"),
        ((VehicleModelType)470, "Patriot"), ((VehicleModelType)489, "Rancher"),
        ((VehicleModelType)494, "Hotring Racer"), ((VehicleModelType)495, "Sandking"), ((VehicleModelType)500, "Mesa"),
        ((VehicleModelType)504, "Bloodring Banger"), ((VehicleModelType)568, "Bandito"), ((VehicleModelType)573, "Dune")
    ];

    private VehicleModelType _model = (VehicleModelType)495;
    private int _nextSpawn;

    [Event]
    public void OnPlayerConnect(Player player, IWorldService world)
    {
        world.SendClientMessage(Color.LightGray, $"{player.Name} {{FFFFFF}}has joined the neverending derby!");
    }

    [Event]
    public void OnPlayerDeath(Player player, Player killer, Weapon reason) => DestroyVehicle(player);

    [Event]
    public void OnPlayerSpawn(Player player, IWorldService world)
    {
        DestroyVehicle(player);

        // Take turns, so vehicles are not stacked on top of each other
        var (position, angle) = Locations.VehicleSpawns[_nextSpawn];
        _nextSpawn = (_nextSpawn + 1) % Locations.VehicleSpawns.Length;

        var vehicle = world.CreateVehicle(_model, position, angle, Random.Shared.Next(128), Random.Shared.Next(128),
            addSiren: true, parent: player.Entity);
        player.PutInVehicle(vehicle, 0);
    }

    // Leaving your vehicle is not allowed
    [Event]
    public void OnPlayerStateChange(Player player, PlayerState newState, PlayerState oldState)
    {
        var vehicle = player.GetComponentInChildren<Vehicle>();

        if (oldState == PlayerState.Driving && newState == PlayerState.OnFoot && vehicle != null)
            player.PutInVehicle(vehicle, 0);
    }

    [PlayerCommand("kill")]
    public void Kill(Player player)
    {
        player.Health = 0;
    }

    [Timer(3000)]
    public void CheckBounds(IEntityManager entities)
    {
        foreach (var player in entities.GetComponents<Player>())
        {
            var vehicle = player.GetComponentInChildren<Vehicle>();

            if (vehicle != null && player.Position.Z < MinimumHeight)
                vehicle.Health = -1;
        }
    }

    [Timer(10 * 60 * 1000)]
    public void ChangeVehicle(IWorldService world)
    {
        var choices = Vehicles.Where(v => v.Model != _model).ToArray();
        var (model, name) = choices[Random.Shared.Next(choices.Length)];

        _model = model;
        world.GameText($"vehicle change!~n~{name}", TimeSpan.FromMilliseconds(5000), GameTextStyle.Style6);
    }

    private static void DestroyVehicle(Player player)
    {
        player.GetComponentInChildren<Vehicle>()?.DestroyEntity();
    }
}
