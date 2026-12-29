namespace Derby.Components;

/// <summary>Which view of the arena a player sees during class selection.</summary>
public class ViewComponent : Component
{
    public int Index { get; set; }

    public int ClassId { get; set; }
}
