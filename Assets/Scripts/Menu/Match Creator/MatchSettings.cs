public static class MatchSettings
{
    public static string MapName { get; private set; }
    public static int BotCount { get; private set; }
    public static int Difficulty { get; private set; }
    public static bool IsCampaign { get; private set; }

    public static void SetNewMatchSettings(string mapName, int botCount, int difficulty, bool isCampaign)
    {
        if (string.IsNullOrEmpty(mapName))
        {
            UnityEngine.Debug.LogError("Map name was null or empty. Aborted.");
            return;
        }

        MapName = mapName;
        BotCount = botCount;
        Difficulty = difficulty;
        IsCampaign = isCampaign;
    }
}
