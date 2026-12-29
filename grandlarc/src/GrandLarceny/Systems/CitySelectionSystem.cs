using System.Numerics;
using GrandLarceny.Components;
using GrandLarceny.Data;
using SampSharp.OpenMp.Core.Std.Chrono;

namespace GrandLarceny.Systems;

/// <summary>
/// The player first picks a city from a spectator view, and then a skin with the normal class selection.
/// </summary>
public class CitySelectionSystem : ISystem
{
    private static readonly int[] Skins =
    [
        298, 299, 300, 301, 302, 303, 304, 305, 280, 281, 282, 283, 284, 285, 286, 287, 288, 289, 265, 266, 267, 268,
        269, 270, 1, 2, 3, 4, 5, 6, 8, 42, 65, 86, 119, 149, 208, 273, 289, 47, 48, 49, 50, 51, 52, 53, 54, 55, 56, 57,
        58, 68, 69, 70, 71, 72, 73, 75, 76, 78, 79, 80, 81, 82, 83, 84, 85, 87, 88, 89, 91, 92, 93, 95, 96, 97, 98, 99
    ];

    private readonly Dictionary<City, TextDraw> _cityNames = [];
    private TextDraw _help = null!;

    [Event]
    public void OnGameModeInit(IServerService server, IWorldService world)
    {
        foreach (var skin in Skins)
            server.AddPlayerClass(skin, new Vector3(1759.0189f, -1898.1260f, 13.5622f), 266.4503f);

        AddCityName(world, City.LosSantos, "Los Santos");
        AddCityName(world, City.SanFierro, "San Fierro");
        AddCityName(world, City.LasVenturas, "Las Venturas");

        _help = world.CreateTextDraw(new Vector2(10, 415),
            " Press ~b~~k~~GO_LEFT~ ~w~or ~b~~k~~GO_RIGHT~ ~w~to switch cities.~n~ Press ~r~~k~~PED_FIREWEAPON~ ~w~to select.");
        _help.UseBox = true;
        _help.BoxColor = new Color(0x22, 0x22, 0x22, 0xBB);
        _help.LetterSize = new Vector2(0.3f, 1);
        _help.TextSize = new Vector2(400, 40);
        _help.Font = TextDrawFont.Slim;
        _help.Shadow = 0;
        _help.Outline = 1;
        _help.ForeColor = Color.White;
        _help.BackColor = Color.Black;
    }

    [Event]
    public void OnPlayerConnect(Player player)
    {
        if (!player.IsNpc)
            player.AddComponent<CitySelectionComponent>();
    }

    [Event]
    public bool OnPlayerRequestClass(Player player, Class selected)
    {
        var citizen = player.GetComponent<CitizenComponent>();

        if (citizen != null)
        {
            ShowClassSelection(player, citizen.City);
            return true;
        }

        // No city yet: keep the player in spectator mode until one is chosen
        if (player.State != PlayerState.Spectating)
        {
            player.ToggleSpectating(true);
            _help.Show(player);
        }

        return false;
    }

    [Event]
    public void OnPlayerUpdate(CitySelectionComponent selection, TimePoint now)
    {
        var player = selection.GetComponent<Player>()!;

        if (selection.City == City.None)
        {
            Switch(selection, player, City.LosSantos);
            return;
        }

        if (DateTime.UtcNow - selection.LastSwitch < TimeSpan.FromMilliseconds(500))
            return;

        player.GetKeys(out var keys, out _, out var leftRight);

        if (keys.HasFlag(Keys.Fire))
        {
            player.AddComponent<CitizenComponent>(selection.City);

            _help.Hide(player);
            foreach (var name in _cityNames.Values)
                name.Hide(player);

            selection.Destroy();
            player.ToggleSpectating(false);
        }
        else if (leftRight > 0)
        {
            Switch(selection, player, selection.City == City.LasVenturas ? City.LosSantos : selection.City + 1);
        }
        else if (leftRight < 0)
        {
            Switch(selection, player, selection.City == City.LosSantos ? City.LasVenturas : selection.City - 1);
        }
    }

    private void AddCityName(IWorldService world, City city, string name)
    {
        var text = world.CreateTextDraw(new Vector2(10, 380), name);
        text.UseBox = false;
        text.LetterSize = new Vector2(1.25f, 3);
        text.Font = TextDrawFont.Diploma;
        text.Shadow = 0;
        text.Outline = 1;
        text.ForeColor = new Color(0xEE, 0xEE, 0xEE);
        text.BackColor = Color.Black;

        _cityNames[city] = text;
    }

    private void Switch(CitySelectionComponent selection, Player player, City city)
    {
        selection.City = city;
        selection.LastSwitch = DateTime.UtcNow;
        player.PlaySound(1052);
        player.Interior = 0;

        var (camera, lookAt) = city switch
        {
            City.SanFierro => (new Vector3(-1300.8754f, 68.0546f, 129.4823f), new Vector3(-1817.9412f, 769.3878f, 132.6589f)),
            City.LasVenturas => (new Vector3(1310.6155f, 1675.9182f, 110.7390f), new Vector3(2285.2944f, 1919.3756f, 68.2275f)),
            _ => (new Vector3(1630.6136f, -2286.0298f, 110), new Vector3(1887.6034f, -1682.1442f, 47.6167f))
        };

        player.CameraPosition = camera;
        player.SetCameraLookAt(lookAt);

        foreach (var (key, name) in _cityNames)
        {
            if (key == city)
                name.Show(player);
            else
                name.Hide(player);
        }
    }

    private static void ShowClassSelection(Player player, City city)
    {
        var (interior, position, angle, camera) = city switch
        {
            City.SanFierro => (3, new Vector3(-2673.8381f, 1399.7424f, 918.3516f), 181f, new Vector3(-2673.2776f, 1394.3859f, 918.3516f)),
            City.LasVenturas => (3, new Vector3(349.0453f, 193.2271f, 1014.1797f), 286.25f, new Vector3(352.9164f, 194.5702f, 1014.1875f)),
            _ => (11, new Vector3(508.7362f, -87.4335f, 998.9609f), 0f, new Vector3(508.7362f, -83.4335f, 998.9609f))
        };

        player.Interior = interior;
        player.Position = position;
        player.Angle = angle;
        player.CameraPosition = camera;
        player.SetCameraLookAt(position);
    }
}
