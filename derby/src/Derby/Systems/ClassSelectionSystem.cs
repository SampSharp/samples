using Derby.Components;
using Derby.Data;

namespace Derby.Systems;

public class ClassSelectionSystem : ISystem
{
    [Event]
    public void OnPlayerRequestClass(Player player, Class selected)
    {
        var view = player.GetComponent<ViewComponent>() ?? player.AddComponent<ViewComponent>();

        // With three classes, the next one is one step to the right and any other change is a step to the left
        var step = (selected.Id - view.ClassId + 3) % 3 == 1 ? 1 : -1;
        view.ClassId = selected.Id;
        view.Index = (view.Index + step + Locations.Views.Length) % Locations.Views.Length;

        var (camera, lookAt) = Locations.Views[view.Index];
        player.CameraPosition = camera;
        player.SetCameraLookAt(lookAt);
    }
}
