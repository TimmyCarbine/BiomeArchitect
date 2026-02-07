using Godot;
using System;
using System.Collections.Generic;
using BiomeArchitect.Biomes;
using BiomeArchitect.Grid;

namespace BiomeArchitect.Debug
{
    public sealed partial class BiomeDebugRenderer : Node
    {
        private const int SOURCE_ID = 0;
        private static readonly Vector2I ATLAS_COORDS = new Vector2I(0, 0);
        private const int ALT_SKY = 1;
        private const int ALT_SURFACE = 2;
        private const int ALT_UNDERGROUND = 3;

        [Export] private TileMapLayer _regionLayer = null!;
        [Export] private TileMapLayer _seedLayer = null!;

        public void RenderAll(WorldGrid grid)
        {
            if (grid == null) throw new ArgumentNullException(nameof(grid));

            RenderRegions(grid);
            RenderSeeds(grid);
        }

        private void RenderRegions(WorldGrid grid)
        {
            _regionLayer.Clear();
            for (int y = 0; y < grid.Height; y++)
            {
                for (int x = 0; x < grid.Width; x++)
                {
                    GridCell cell = grid.GetCell(x, y);
                    int alt = cell.Region switch
                    {
                        WorldRegion.Sky => ALT_SKY,
                        WorldRegion.Surface => ALT_SURFACE,
                        WorldRegion.Underground => ALT_UNDERGROUND,
                        _ => 0                        
                    };

                    _regionLayer.SetCell(new Vector2I(x, y), SOURCE_ID, ATLAS_COORDS, alt);
                }
            }
        }

        private void RenderSeeds(WorldGrid grid)
        {
            _seedLayer.Clear();

            Dictionary<string, int> biomeAltById = new Dictionary<string, int>(StringComparer.Ordinal);

            var biomes = BiomeDefs.All;
            for (int i = 0; i < biomes.Count; i++)
            {
                BiomeDef biome = biomes[i];
                if (!string.IsNullOrWhiteSpace(biome.BiomeId))
                {
                    biomeAltById[biome.BiomeId] = biome.DebugAltTileId;
                }
            }

            for (int y = 0; y < grid.Height; y++)
            {
                for (int x = 0; x < grid.Width; x++)
                {
                    GridCell cell = grid.GetCell(x, y);

                    if (cell.BiomeId == null) continue;

                    int alt = biomeAltById.TryGetValue(cell.BiomeId, out int foundAlt) ? foundAlt : 0;
                    _seedLayer.SetCell(new Vector2I(x, y), SOURCE_ID, ATLAS_COORDS, alt);
                }
            }
        }
    }
}