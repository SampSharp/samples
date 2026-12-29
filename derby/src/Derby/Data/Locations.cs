using System.Numerics;

namespace Derby.Data;

public static class Locations
{
    public static readonly (Vector3 Position, float Angle)[] VehicleSpawns =
    [
        (new Vector3(-286.0154f, 2170.4055f, 113.1998f), 24.9575f),
        (new Vector3(-282.2158f, 2171.8750f, 113.0660f), 356.8835f),
        (new Vector3(-277.9834f, 2171.0759f, 112.9337f), 324.5068f),
        (new Vector3(-275.2377f, 2167.6433f, 112.9016f), 315.8257f),
        (new Vector3(-282.1338f, 2164.4744f, 113.1198f), 340.6168f)
    ];

    public static readonly (Vector3 Camera, Vector3 LookAt)[] Views =
    [
        (new Vector3(-491.6039f, 2507.6335f, 192.6075f), new Vector3(-490.9164f, 2506.9109f, 192.2130f)),
        (new Vector3(129.4124f, 2392.3538f, 208.0453f), new Vector3(128.5621f, 2391.8315f, 207.6809f)),
        (new Vector3(59.2768f, 2085.0254f, 215.9476f), new Vector3(58.7588f, 2085.8782f, 215.5232f)),
        (new Vector3(-388.2449f, 2133.5051f, 179.3613f), new Vector3(-387.4951f, 2134.1648f, 178.9019f))
    ];
}
