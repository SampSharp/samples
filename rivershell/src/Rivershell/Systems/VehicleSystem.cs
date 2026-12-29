using System.Numerics;
using Rivershell.Components;
using Rivershell.Data;

namespace Rivershell.Systems;

public class VehicleSystem(Teams teams) : ISystem
{
    private const int RespawnDelay = 100;

    [Event]
    public void OnGameModeInit(IWorldService world)
    {
        void Add(VehicleModelType model, float x, float y, float z, float angle, int color1, int color2)
        {
            world.CreateVehicle(model, new Vector3(x, y, z), angle, color1, color2, RespawnDelay);
        }

        // The boats which have to be captured
        AddTargetBoat(world, teams.Blue,
            new Vector3(2184.7156f, -188.5401f, -0.0239f), 0, 114, 1);
        AddTargetBoat(world, teams.Green,
            new Vector3(2380.0542f, 535.2582f, -0.0272f), 178.4999f, 79, 7);

        // Green dinghies
        Add(VehicleModelType.Dinghy, 2096.0833f, -168.7771f, 0.3528f, 4.5000f, 114, 1);
        Add(VehicleModelType.Dinghy, 2103.2510f, -168.7598f, 0.3528f, 3.1800f, 114, 1);
        Add(VehicleModelType.Dinghy, 2099.4966f, -168.8216f, 0.3528f, 2.8200f, 114, 1);
        Add(VehicleModelType.Dinghy, 2107.1143f, -168.7798f, 0.3528f, 3.1800f, 114, 1);
        Add(VehicleModelType.Dinghy, 2111.0674f, -168.7609f, 0.3528f, 3.1800f, 114, 1);
        Add(VehicleModelType.Dinghy, 2114.8933f, -168.7898f, 0.3528f, 3.1800f, 114, 1);
        Add(VehicleModelType.Dinghy, 2167.2217f, -169.0570f, 0.3528f, 3.1800f, 114, 1);
        Add(VehicleModelType.Dinghy, 2170.4294f, -168.9724f, 0.3528f, 3.1800f, 114, 1);
        Add(VehicleModelType.Dinghy, 2173.7952f, -168.9217f, 0.3528f, 3.1800f, 114, 1);
        Add(VehicleModelType.Dinghy, 2177.0386f, -168.9767f, 0.3528f, 3.1800f, 114, 1);
        Add(VehicleModelType.Dinghy, 2161.5786f, -191.9538f, 0.3528f, 89.1000f, 114, 1);
        Add(VehicleModelType.Dinghy, 2161.6394f, -187.2925f, 0.3528f, 89.1000f, 114, 1);
        Add(VehicleModelType.Dinghy, 2161.7610f, -183.0225f, 0.3528f, 89.1000f, 114, 1);
        Add(VehicleModelType.Dinghy, 2162.0283f, -178.5106f, 0.3528f, 89.1000f, 114, 1);
        // Green mavericks
        Add(VehicleModelType.Maverick, 2088.7905f, -227.9593f, 8.3662f, 0.0000f, 114, 1);
        Add(VehicleModelType.Maverick, 2204.5991f, -225.3703f, 8.2400f, 0.0000f, 114, 1);
        // Blue dinghies
        Add(VehicleModelType.Dinghy, 2370.3198f, 518.3151f, 0.1240f, 180.3600f, 79, 7);
        Add(VehicleModelType.Dinghy, 2362.6484f, 518.3978f, 0.0598f, 180.3600f, 79, 7);
        Add(VehicleModelType.Dinghy, 2358.6550f, 518.2167f, 0.2730f, 180.3600f, 79, 7);
        Add(VehicleModelType.Dinghy, 2366.5544f, 518.2680f, 0.1080f, 180.3600f, 79, 7);
        Add(VehicleModelType.Dinghy, 2354.6321f, 518.1960f, 0.3597f, 180.3600f, 79, 7);
        Add(VehicleModelType.Dinghy, 2350.7449f, 518.1929f, 0.3597f, 180.3600f, 79, 7);
        Add(VehicleModelType.Dinghy, 2298.8977f, 518.4470f, 0.3597f, 180.3600f, 79, 7);
        Add(VehicleModelType.Dinghy, 2295.6118f, 518.3963f, 0.3597f, 180.3600f, 79, 7);
        Add(VehicleModelType.Dinghy, 2292.3237f, 518.4249f, 0.3597f, 180.3600f, 79, 7);
        Add(VehicleModelType.Dinghy, 2289.0901f, 518.4363f, 0.3597f, 180.3600f, 79, 7);
        Add(VehicleModelType.Dinghy, 2304.8232f, 539.7859f, 0.3597f, 270.5998f, 79, 7);
        Add(VehicleModelType.Dinghy, 2304.6936f, 535.0454f, 0.3597f, 270.5998f, 79, 7);
        Add(VehicleModelType.Dinghy, 2304.8245f, 530.3308f, 0.3597f, 270.5998f, 79, 7);
        Add(VehicleModelType.Dinghy, 2304.8142f, 525.7471f, 0.3597f, 270.5998f, 79, 7);
        // Blue mavericks
        Add(VehicleModelType.Maverick, 2260.2637f, 578.5220f, 8.1223f, 182.3401f, 79, 7);
        Add(VehicleModelType.Maverick, 2379.9792f, 580.0323f, 8.0178f, 177.9601f, 79, 7);
    }

    // Only called for vehicles which have a TargetBoatComponent
    [Event]
    public void OnVehicleStreamIn(TargetBoatComponent boat, Player player)
    {
        if (teams.Of(player) is not { } team)
            return;

        var vehicle = boat.GetComponent<Vehicle>()!;

        // Defenders can not take the boat
        vehicle.SetParametersForPlayer(player, vehicle.Parameters with
        {
            Objective = VehicleParameterValue.On,
            Doors = team.Id == boat.TeamId ? VehicleParameterValue.Off : VehicleParameterValue.On
        });
    }

    private static void AddTargetBoat(IWorldService world, Team team, Vector3 position, float angle, int color1,
        int color2)
    {
        var boat = world.CreateVehicle(VehicleModelType.Reefer, position, angle, color1, color2, RespawnDelay);
        boat.AddComponent<TargetBoatComponent>(team.Id);
    }
}
