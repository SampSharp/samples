using System.Numerics;
using Rivershell.Data;

namespace Rivershell.Systems;

public class ServerSystem : ISystem
{
    [Event]
    public void OnGameModeInit(IServerService server, IWorldService world)
    {
        server.SetGameModeText("Rivershell");
        server.ShowPlayerMarkers(PlayerMarkersMode.Off);
        server.ShowNameTags(true);
        server.SetNameTagDrawDistance(110);
        server.SetWorldTime(17);
        server.UsePlayerPedAnims();
        server.EnableVehicleFriendlyFire();
        server.DisableInteriorEnterExits();
        world.SetWeather(11);

        AddClass(server, Teams.GreenId, 162, new Vector3(2117.0129f, -224.4389f, 8.15f), 0);
        AddClass(server, Teams.GreenId, 157, new Vector3(2148.6606f, -224.3336f, 8.15f), 347.1396f);
        AddClass(server, Teams.BlueId, 154, new Vector3(2352.9873f, 580.3051f, 7.7813f), 178.1424f);
        AddClass(server, Teams.BlueId, 138, new Vector3(2281.1504f, 567.6248f, 7.7813f), 163.7289f);
    }

    private static void AddClass(IServerService server, int team, int skin, Vector3 position, float angle)
    {
        server.AddPlayerClass(team, skin, position, angle,
            Weapon.M4, 100, Weapon.MP5, 200, Weapon.Sniper, 10);
    }
}
