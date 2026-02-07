using System;

namespace BiomeArchitect.Grid
{
    public sealed class WorldGrid
    {
        public int Width { get; }
        public int Height { get; }
        public int SkyRows { get; }
        public int SurfaceRows { get; }
        public int SurfaceStartY => SkyRows;
        public int UndergroundStartY => SkyRows + SurfaceRows;

        private readonly GridCell[,] _cells;

        public WorldGrid(int width, int height, int skyRows, int surfaceRows)
        {
            if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));
            if (skyRows < 0) throw new ArgumentOutOfRangeException(nameof(skyRows));
            if (surfaceRows < 0) throw new ArgumentOutOfRangeException(nameof(surfaceRows));
            if (skyRows + surfaceRows > height) throw new ArgumentException("skyRows + surfaceRows must be <= height");

            Width = width;
            Height = height;
            SkyRows = skyRows;
            SurfaceRows = surfaceRows;

            _cells = new GridCell[Width, Height];
            BuildCells();
        }



        private void BuildCells()
        {
            for (int y = 0; y < Height; y++)
            {
                WorldRegion region = GetRegionForY(y);

                for (int x = 0; x < Width; x++)
                {
                    _cells[x, y] = new GridCell(x, y, region);
                }
            }
        }



        public WorldRegion GetRegionForY(int y)
        {
            if (y < SkyRows) return WorldRegion.Sky;
            if (y < SkyRows + SurfaceRows) return WorldRegion.Surface;
            return WorldRegion.Underground;
        }



        public bool InBounds(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height;



        public GridCell? GetCellOrNull(int x, int y)
        {
            if (!InBounds(x, y)) return null;
            return _cells[x, y];
        }



        public GridCell GetCell(int x, int y)
        {
            if (!InBounds(x, y)) throw new ArgumentOutOfRangeException($"({x}, {y}) is outside world grid bounds.");
            return _cells[x, y];
        }



        public void ClearAllBiomes()
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    _cells[x, y].ClearBiome();
                }
            }
        }
    }
}