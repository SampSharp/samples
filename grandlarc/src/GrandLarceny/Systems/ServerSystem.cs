namespace GrandLarceny.Systems;

public class ServerSystem : ISystem
{
    [Event]
    public void OnGameModeInit(IServerService server, IWorldService world)
    {
        server.SetGameModeText("Grand Larceny");
        server.ShowPlayerMarkers(PlayerMarkersMode.Global);
        server.ShowNameTags(true);
        server.SetNameTagDrawDistance(40);
        server.EnableStuntBonus(false);
        server.DisableInteriorEnterExits();
        server.SetWorldTime(11);
        world.SetWeather(2);
    }
}
