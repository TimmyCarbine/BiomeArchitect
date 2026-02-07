using Godot;
using System.Collections.Generic;

namespace BiomeArchitect.Grid
{
    public static class WorldGridNeighbours
    {



        
        public static bool InBounds(this WorldGrid grid, int x, int y)
        {
            return x >= 0 && y >= 0 && x < grid.Width && y < grid.Height;
        }



        public static IEnumerable<Vector2I> CardinalPositions(int x, int y)
        {
            yield return new Vector2I(x - 1, y);
            yield return new Vector2I(x + 1, y);
            yield return new Vector2I(x, y - 1);
            yield return new Vector2I(x, y + 1);
        }
    }
}