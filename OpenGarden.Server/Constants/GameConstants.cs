namespace OpenGarden.Server.Constants;

public static class GameConstants
{
    public const int MapSize = 512;
    public const int ChunkSize = 32;
    public const int RenderDistance = 3;
    public const int ChunksPerSide = MapSize / ChunkSize;

    public const int HarvestCost = 10;
    public const int PlantCost = 5;
    public const int GrowthTimeSeconds = 30;

    public const int MaxEnergy = 100;
    public const int GuestMaxEnergy = 50;
    public const int EnergyRegenSeconds = 6;
    public const int GuestEnergyRegenSeconds = 10;
    public const int StarterSeedsPerType = 1000;
    public const int RipeSeedsMin = 3;
    public const int RipeSeedsMax = 5;

    public const int SpawnIntervalSeconds = 15;
}
