using GrandLarceny.Data;

namespace GrandLarceny.Components;

/// <summary>A player who has chosen a city to live in.</summary>
public class CitizenComponent(City city) : Component
{
    public City City { get; } = city;
}
