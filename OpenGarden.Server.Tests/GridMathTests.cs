using OpenGarden.Server.Constants;
using OpenGarden.Server.Utils;

namespace OpenGarden.Server.Tests;

public class GridMathTests
{
    private const int Chunk = GameConstants.ChunkSize;
    private const int LastCell = GameConstants.MapSize - 1;
    private const int LastChunk = GameConstants.ChunksPerSide - 1;
    private const int MidChunk = GameConstants.ChunksPerSide / 2;

    private const int Radius = GameConstants.RenderDistance;

    [Theory]
    [InlineData(0, 0, 0, 0)]                               // first cell
    [InlineData(Chunk - 1, Chunk - 1, 0, 0)]               // last cell of the first chunk
    [InlineData(Chunk, 0, 1, 0)]                           // first cell of the next chunk (x)
    [InlineData(0, Chunk, 0, 1)]                           // first cell of the next chunk (y)
    [InlineData(LastCell, LastCell, LastChunk, LastChunk)] // last cell of the map
    public void GetChunk_ReturnsExpectedChunk(int x, int y, int chunkX, int chunkY)
    {
        Assert.Equal(new ChunkCoord(chunkX, chunkY), GridMath.GetChunk(new CellCoord(x, y)));
    }

    // Each case: center chunk (cx, cy) and the expected INCLUSIVE chunk range
    // (minChunkX, maxChunkX, minChunkY, maxChunkY). Cell bounds are derived in the test.
    public static TheoryData<int, int, int, int, int, int> BoundsCases => new()
    {
        // middle: full neighbourhood, no clipping
        { MidChunk, MidChunk,
          MidChunk - Radius, MidChunk + Radius,
          MidChunk - Radius, MidChunk + Radius },

        // top-left corner: clipped at 0 on both axes
        { 0, 0,
          0, Radius,
          0, Radius },

        // bottom-right corner: clipped at the last chunk on both axes
        { LastChunk, LastChunk,
          LastChunk - Radius, LastChunk,
          LastChunk - Radius, LastChunk },

        // left edge: clipped on x only
        { 0, MidChunk,
          0, Radius,
          MidChunk - Radius, MidChunk + Radius },

        // top edge: clipped on y only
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
    [InlineData(GameConstants.MapSize, 0, false)]
    [InlineData(0, GameConstants.MapSize, false)]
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
