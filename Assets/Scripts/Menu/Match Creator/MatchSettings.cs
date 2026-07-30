public static class MatchSettings
{
    public static int MapIndex { get; private set; }
    public static int BotCount { get; private set; }
    public static int Difficulty { get; private set; }

    public static void SetNewMatchSettings(int mapIndex, int botCount, int difficulty)
    {
        if (mapIndex == 0)
        {
            UnityEngine.Debug.LogError("Tried to set match settings map index to 0. Aborted.");
            return;
        }

        MapIndex = mapIndex;
        BotCount = botCount;
        Difficulty = difficulty;
    }
}
