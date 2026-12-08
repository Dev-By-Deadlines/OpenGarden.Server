namespace OpenGarden.Server.Constants;

public static class GameConstants
{
    // Defaults live here. Anything in the "Game" config section overrides them.
    public static int MapSize { get; private set; } = 4096;
    public static int ChunkSize { get; private set; } = 64;
    public static int RenderDistance { get; private set; } = 6;
    public static int ChunksPerSide => MapSize / ChunkSize;

    public static int HarvestCost { get; private set; } = 5;
    public static int PlantCost { get; private set; } = 5;
    public static int GrowthTimeSeconds { get; private set; } = 1800;

    public static int MaxEnergy { get; private set; } = 100;
    public static int GuestMaxEnergy { get; private set; } = 25;
    public static int EnergyRegenSeconds { get; private set; } = 6;
    public static int GuestEnergyRegenSeconds { get; private set; } = 10;
    public static int StarterSeedsPerType { get; private set; } = 3;
    public static int RipeSeedsMin { get; private set; } = 3;
    public static int RipeSeedsMax { get; private set; } = 5;

    public static int SpawnIntervalSeconds { get; private set; } = 360;

    // Call once at startup, before anything reads a constant.
    public static void Load(IConfiguration config)
    {
        var s = config.GetSection("Game");

        MapSize = s.GetValue("MapSize", MapSize);
        ChunkSize = s.GetValue("ChunkSize", ChunkSize);
        RenderDistance = s.GetValue("RenderDistance", RenderDistance);

        HarvestCost = s.GetValue("HarvestCost", HarvestCost);
        PlantCost = s.GetValue("PlantCost", PlantCost);
        GrowthTimeSeconds = s.GetValue("GrowthTimeSeconds", GrowthTimeSeconds);

        MaxEnergy = s.GetValue("MaxEnergy", MaxEnergy);
        GuestMaxEnergy = s.GetValue("GuestMaxEnergy", GuestMaxEnergy);
        EnergyRegenSeconds = s.GetValue("EnergyRegenSeconds", EnergyRegenSeconds);
        GuestEnergyRegenSeconds = s.GetValue("GuestEnergyRegenSeconds", GuestEnergyRegenSeconds);
        StarterSeedsPerType = s.GetValue("StarterSeedsPerType", StarterSeedsPerType);
        RipeSeedsMin = s.GetValue("RipeSeedsMin", RipeSeedsMin);
        RipeSeedsMax = s.GetValue("RipeSeedsMax", RipeSeedsMax);

        SpawnIntervalSeconds = s.GetValue("SpawnIntervalSeconds", SpawnIntervalSeconds);
    }

    // For tests only: set the grid values explicitly.
    public static void SetGridForTests(int mapSize, int chunkSize, int renderDistance)
    {
        MapSize = mapSize;
        ChunkSize = chunkSize;
        RenderDistance = renderDistance;
    }
}
