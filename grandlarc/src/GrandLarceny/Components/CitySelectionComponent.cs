using GrandLarceny.Data;

namespace GrandLarceny.Components;

/// <summary>A player who is choosing a city.</summary>
public class CitySelectionComponent : Component
{
    public City City { get; set; } = City.None;

    public DateTime LastSwitch { get; set; }
}
