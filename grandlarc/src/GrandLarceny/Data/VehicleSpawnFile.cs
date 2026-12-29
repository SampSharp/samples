using System.Globalization;
using System.Numerics;

namespace GrandLarceny.Data;

public record struct VehicleSpawn(VehicleModelType Model, Vector3 Position, float Angle, int Color1, int Color2);

public static class VehicleSpawnFile
{
    /// <summary>
    /// Reads lines of the form <c>model,x,y,z,angle,color1,color2 ; comment</c>. Other lines are skipped.
    /// </summary>
    public static IEnumerable<VehicleSpawn> Read(string path)
    {
        foreach (var line in File.ReadLines(path))
        {
            var end = line.IndexOf(';');
            if (end <= 0)
                continue;

            var values = line[..end].Split(',', StringSplitOptions.TrimEntries);

            if (values.Length == 7 &&
                int.TryParse(values[0], out var model) &&
                TryParse(values[1], out var x) &&
                TryParse(values[2], out var y) &&
                TryParse(values[3], out var z) &&
                TryParse(values[4], out var angle) &&
                int.TryParse(values[5], out var color1) &&
                int.TryParse(values[6], out var color2))
            {
                yield return new VehicleSpawn((VehicleModelType)model, new Vector3(x, y, z), angle, color1, color2);
            }
        }
    }

    private static bool TryParse(string value, out float result)
    {
        return float.TryParse(value, CultureInfo.InvariantCulture, out result);
    }
}
