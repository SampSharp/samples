using System.Numerics;

namespace Rivershell.Data;

public class Team
{
    public required int Id { get; init; }
    public required Color Color { get; init; }
    public required string Name { get; init; }

    /// <summary>Where the team has to bring the boat of the enemy.</summary>
    public required Vector3 Target { get; init; }

    /// <summary>Camera position while waiting to respawn, when the killer is gone.</summary>
    public required Vector3 SpectatePosition { get; init; }

    public required Vector3 SpectateLookAt { get; init; }
    public required Vector3 ResupplyPosition { get; init; }

    /// <summary>The boat this team has to capture. It is parked at the base of the enemy.</summary>
    public Vehicle? TargetBoat { get; set; }

    public int Captures { get; set; }
}
