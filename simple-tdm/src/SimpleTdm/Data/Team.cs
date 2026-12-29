namespace SimpleTdm.Data;

public static class Team
{
    public const int Blue = 0;
    public const int Red = 1;
    public const int None = 255;

    public static int Random() => System.Random.Shared.Next(2);
}
