using GrandLarceny.Data;

namespace GrandLarceny.Systems;

public class VehicleSystem : ISystem
{
    private static readonly string[] Files =
    [
        "trains", "pilots",
        "lv_law", "lv_airport", "lv_gen",
        "sf_law", "sf_airport", "sf_gen",
        "ls_law", "ls_airport", "ls_gen_inner", "ls_gen_outer",
        "whetstone", "bone", "flint", "tierra", "red_county"
    ];

    [Event]
    public void OnGameModeInit(IWorldService world)
    {
        var count = 0;

        foreach (var file in Files)
        {
            // The server runs from its own folder, which has the scriptfiles of this project (see openmp/scriptfiles)
            foreach (var spawn in VehicleSpawnFile.Read($"scriptfiles/vehicles/{file}.txt"))
            {
                world.CreateStaticVehicle(spawn.Model, spawn.Position, spawn.Angle, spawn.Color1, spawn.Color2);
                count++;
            }
        }

        Console.WriteLine($"Loaded {count} vehicles.");
    }
}
