namespace DockerSample;

public class HelloSystem : ISystem
{
    [Event]
    public void OnGameModeInit(IServerService server)
    {
        server.SetGameModeText("Docker sample");
        Console.WriteLine($"Hello from .NET {Environment.Version} in {(OperatingSystem.IsLinux() ? "Linux" : "Windows")}!");
    }

    [Event]
    public void OnPlayerConnect(Player player)
    {
        player.SendClientMessage("Welcome to the SampSharp Docker sample!");
    }
}
