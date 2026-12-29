using System.Numerics;

namespace SimpleTdm.Data;

public record Map(string Name, int Interior, Vector3 BlueSpawn, Vector3 RedSpawn)
{
    public static readonly Map[] All =
    [
        new("Jefferson motel", 15,
            new Vector3(2192.8801f, -1141.5604f, 1031.9156f), new Vector3(2222.1797f, -1149.0387f, 1028.5592f)),
        new("LVPD", 3,
            new Vector3(194.1510f, 158.1058f, 1004.4304f), new Vector3(284.6884f, 172.7467f, 1009.0396f)),
        new("Stadium", 14,
            new Vector3(-1350.6875f, 1591.8798f, 1053.7849f), new Vector3(-1494.3888f, 1564.8684f, 1054.8218f))
    ];
}
