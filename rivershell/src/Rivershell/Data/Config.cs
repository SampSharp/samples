namespace Rivershell.Data;

public static class Config
{
    public const int CapturesToWin = 5;
    public static readonly TimeSpan RespawnDelay = TimeSpan.FromSeconds(20);
    public static readonly TimeSpan ResupplyDelay = TimeSpan.FromSeconds(30);
}
