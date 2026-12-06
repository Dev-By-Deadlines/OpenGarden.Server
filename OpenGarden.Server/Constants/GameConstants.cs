namespace OpenGarden.Server.Constants;

public static class GameConstants
{
    public const int MapSize = 1024;
    public const int ChunkSize = 64;
    public const int RenderDistance = 4;
    public const int ChunksPerSide = MapSize / ChunkSize;

    public const int HarvestCost = 5;
    public const int PlantCost = 5;
    public const int GrowthTimeSeconds = 3600;

    public const int MaxEnergy = 100;
    public const int GuestMaxEnergy = 50;
    public const int EnergyRegenSeconds = 6;
    public const int GuestEnergyRegenSeconds = 10;
    public const int StarterSeedsPerType = 3;
    public const int RipeSeedsMin = 3;
    public const int RipeSeedsMax = 5;

    public const int SpawnIntervalSeconds = 180;
}
