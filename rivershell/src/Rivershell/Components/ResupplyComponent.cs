namespace Rivershell.Components;

/// <summary>Remembers when a player was last resupplied.</summary>
public class ResupplyComponent : Component
{
    public DateTime NextResupply { get; set; }
}
