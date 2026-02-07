using System;

namespace BiomeArchitect.Grid
{
    public sealed class GridCell
    {
        public int X { get; }
        public int Y { get; }
        public WorldRegion Region { get; }
        public string? BiomeId { get; private set; }
        public bool IsSeed { get; private set; }

        public GridCell(int x, int y, WorldRegion region)
        {
            X = x;
            Y = y;
            Region = region;
            BiomeId = null;
            IsSeed = false;
        }



        public bool TryAssignBiome(string biomeId, bool isSeed)
        {
            if (BiomeId != null) return false;

            BiomeId = biomeId;
            IsSeed = isSeed;
            return true;
        }



        public void ClearBiome()
        {
            BiomeId = null;
            IsSeed = false;
        }
    }
}