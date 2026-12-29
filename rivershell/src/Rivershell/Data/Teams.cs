using System.Numerics;

namespace Rivershell.Data;

public class Teams
{
    public const int BlueId = 1;
    public const int GreenId = 2;

    public Team Blue { get; } = new()
    {
        Id = BlueId,
        Color = new Color(0x77, 0x77, 0xDD),
        Name = "~b~BLUE ~w~team",
        Target = new Vector3(2329.4226f, 532.7426f, 0.5862f),
        SpectatePosition = new Vector3(2221.5820f, -273.9985f, 61.7806f),
        SpectateLookAt = new Vector3(2220.9978f, -273.1861f, 61.4606f),
        ResupplyPosition = new Vector3(2318.73f, 590.96f, 6.75f)
    };

    public Team Green { get; } = new()
    {
        Id = GreenId,
        Color = new Color(0x77, 0xCC, 0x77),
        Name = "~g~GREEN ~w~team",
        Target = new Vector3(2135.7368f, -179.8811f, -0.5323f),
        SpectatePosition = new Vector3(2274.8467f, 591.3257f, 30.1311f),
        SpectateLookAt = new Vector3(2275.0503f, 590.3463f, 29.9460f),
        ResupplyPosition = new Vector3(2140.83f, -235.13f, 7.13f)
    };

    public Team? Of(Player player) => player.Team switch
    {
        BlueId => Blue,
        GreenId => Green,
        _ => null
    };

    public Team Enemy(Team team) => team == Blue ? Green : Blue;
}
