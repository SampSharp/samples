using System.Numerics;

namespace Derby.Systems;

public class ArenaSystem : ISystem
{
    [Event]
    public void OnGameModeInit(IServerService server, IWorldService world)
    {
        server.SetGameModeText("Neverending Derby");
        server.EnableStuntBonus(false);
        server.SetWorldTime(20);
        world.SetWeather(18);

        // The same class three times, so the arrow keys can be used to look around
        for (var i = 0; i < 3; i++)
            server.AddPlayerClass(0, new Vector3(-279.9328f, 2166.9966f, 106.6839f), 269.1425f);

        var rotation = new Vector3(-0.9f, -9.22f, -20.04f);
        world.CreateObject(18450, new Vector3(-138.88177f, 2289.22510f, 113.03210f), rotation);
        world.CreateObject(18450, new Vector3(-213.29880f, 2316.17163f, 101.34100f), rotation with { Y = -7.62f });
        world.CreateObject(18450, new Vector3(-29.21287f, 2251.18701f, 121.08775f), new Vector3(-0.9f, -1.5f, -17.64f));
        world.CreateObject(18450, new Vector3(-351.50629f, 2360.31567f, 108.56236f), new Vector3(1.96f, -4.48f, -0.36f));
        world.CreateObject(18450, new Vector3(-431.37790f, 2360.92432f, 105.44030f), new Vector3(1.96f, 0, -0.36f));
    }
}
