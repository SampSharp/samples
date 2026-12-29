namespace SimpleTdm.Systems;

public class CommandSystem : ISystem
{
    private static readonly (string Name, Weapon Weapon, int Ammo, int Price)[] Shop =
    [
        ("Desert Eagle", Weapon.Deagle, 300, 3000),
        ("AK-47", Weapon.AK47, 300, 4500),
        ("M4", Weapon.M4, 300, 5000),
        ("Sniper Rifle", Weapon.Sniper, 90, 6000)
    ];

    [PlayerCommand("help")]
    public void Help(Player player, IDialogService dialogs)
    {
        var dialog = new MessageDialog("Commands",
            "/help - this very same dialog.\n/kill - suicide.\n/shop - weapon shop.", "Close");

        _ = dialogs.ShowAsync(player, dialog);
    }

    [PlayerCommand("kill")]
    public void Kill(Player player)
    {
        player.SendClientMessage("You killed yourself.");
        player.Health = 0;
    }

    [PlayerCommand("shop")]
    public async Task ShowShop(Player player, IDialogService dialogs)
    {
        var dialog = new ListDialog("Weapon Shop", "Buy", "Cancel");

        foreach (var item in Shop)
            dialog.Add($"{item.Name} - ${item.Price}", item);

        var response = await dialogs.ShowAsync(player, dialog);

        // The player may have left while the dialog was open
        if (response.Response != DialogResponse.LeftButton || response.Item?.Tag is not (string name, Weapon weapon, int ammo, int price) || !player)
            return;

        if (player.Money < price)
        {
            player.SendClientMessage($"You don't have enough money to buy the {name} (${price}).");
            return;
        }

        player.GiveMoney(-price);
        player.GiveWeapon(weapon, ammo);
    }
}
