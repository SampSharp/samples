namespace Rivershell.Components;

/// <summary>A player who died and has to wait before playing again.</summary>
public class RespawnComponent(Player? killer, DateTime respawnAt) : Component
{
    public Player? Killer { get; } = killer;

    public DateTime RespawnAt { get; } = respawnAt;

    /// <summary>What the camera is showing, so it is only changed when needed.</summary>
    public SpectateView View { get; set; }
}

public enum SpectateView
{
    None,
    Player,
    Vehicle,
    Base
}
