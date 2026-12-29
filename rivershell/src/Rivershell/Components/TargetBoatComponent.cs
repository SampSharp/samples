namespace Rivershell.Components;

/// <summary>Marks a vehicle as the boat which a team has to capture.</summary>
public class TargetBoatComponent(int teamId) : Component
{
    /// <summary>The team which has to capture the boat. The other team defends it.</summary>
    public int TeamId { get; } = teamId;
}
