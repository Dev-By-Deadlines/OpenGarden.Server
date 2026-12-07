using OpenGarden.Server.Constants;
using OpenGarden.Server.Utils;

namespace OpenGarden.Server.Tests;

public class GridMathTests
{
    // Test world: 16x16 chunks of 64 cells (the same shape as production).
    private const int MapSize = 1024;
    private const int Chunk = 64;
    private const int Radius = 4;
    private const int ChunksPerSide = MapSize / Chunk;

    private const int LastCell = MapSize - 1;
    private const int LastChunk = ChunksPerSide - 1;
    private const int MidChunk = ChunksPerSide / 2;

    public GridMathTests()
    {
        GameConstants.SetGridForTests(MapSize, Chunk, Radius);
    }

    [Theory]
    [InlineData(0, 0, 0, 0)]
    [InlineData(Chunk - 1, Chunk - 1, 0, 0)]
    [InlineData(Chunk, 0, 1, 0)]
    [InlineData(0, Chunk, 0, 1)]
    [InlineData(LastCell, LastCell, LastChunk, LastChunk)]
    public void GetChunk_ReturnsExpectedChunk(int x, int y, int chunkX, int chunkY)
    {
        Assert.Equal(new ChunkCoord(chunkX, chunkY), GridMath.GetChunk(new CellCoord(x, y)));
    }

    public static TheoryData<int, int, int, int, int, int> BoundsCases => new()
    {
        { MidChunk, MidChunk,
          MidChunk - Radius, MidChunk + Radius,
          MidChunk - Radius, MidChunk + Radius },

        { 0, 0,
          0, Radius,
          0, Radius },

        { LastChunk, LastChunk,
          LastChunk - Radius, LastChunk,
          LastChunk - Radius, LastChunk },

        { 0, MidChunk,
          0, Radius,
          MidChunk - Radius, MidChunk + Radius },

        { MidChunk, 0,
          MidChunk - Radius, MidChunk + Radius,
          0, Radius },
    };

    [Theory]
    [MemberData(nameof(BoundsCases))]
    public void GetCellBoundsAroundChunk_ClipsAtMapEdges(
        int cx, int cy,
        int minChunkX, int maxChunkX,
        int minChunkY, int maxChunkY)
    {
        var expected = new CellBounds(
            minChunkX * Chunk, (maxChunkX + 1) * Chunk - 1,
            minChunkY * Chunk, (maxChunkY + 1) * Chunk - 1);

        var bounds = GridMath.GetCellBoundsAroundChunk(new ChunkCoord(cx, cy));

        Assert.Equal(expected, bounds);
    }

    [Theory]
    [InlineData(0, 0, true)]
    [InlineData(LastCell, LastCell, true)]
    [InlineData(-1, 0, false)]
    [InlineData(0, -1, false)]
    [InlineData(MapSize, 0, false)]
    [InlineData(0, MapSize, false)]
    public void IsInWorldBounds_OnlyAcceptsCellsInsideTheMap(int x, int y, bool expected)
    {
        Assert.Equal(expected, GridMath.IsInWorldBounds(x, y));
    }

    [Theory]
    [InlineData(0, 0, true)]
    [InlineData(LastChunk, LastChunk, true)]
    [InlineData(LastChunk, 0, true)]
    [InlineData(0, LastChunk, true)]
    [InlineData(-1, 0, false)]
    [InlineData(0, -1, false)]
    [InlineData(LastChunk + 1, 0, false)]
    [InlineData(0, LastChunk + 1, false)]
    [InlineData(int.MinValue, int.MaxValue, false)]
    public void IsValidChunk_OnlyAcceptsChunksInsideTheMap(int chunkX, int chunkY, bool expected)
    {
        Assert.Equal(expected, GridMath.IsValidChunk(chunkX, chunkY));
    }
}
