namespace GunGame.Components;

public class GunGameComponent : Component
{
    public int Level { get; set; }

    public int KillsAtLevel { get; set; }

    /// <summary>Whether the player is waiting to press the respawn key.</summary>
    public bool IsDead { get; set; } = true;

    public bool HoldingPrimary { get; set; } = true;
}
