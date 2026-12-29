namespace GrandLarceny.Systems;

/// <summary>Shows chat above the head of the player instead of in the chat of everyone.</summary>
public class ChatSystem : ISystem
{
    private const int MaxLength = 144 - 8;

    [Event]
    public bool OnPlayerText(Player player, string text)
    {
        if (text.Length <= MaxLength)
        {
            player.SendClientMessage(Color.LightGray, $">> {text}");
            player.SetChatBubble($"Says: {text}", Color.LightGray, 35, TimeSpan.FromSeconds(10));
        }

        return false;
    }

    [PlayerCommand("me")]
    public void Me(Player player, string action)
    {
        var text = $"* {action}";
        var color = new Color(0xEE, 0x66, 0xEE);

        player.SendClientMessage(color, text);
        player.SetChatBubble(text, color, 30, TimeSpan.FromSeconds(10));
    }
}
