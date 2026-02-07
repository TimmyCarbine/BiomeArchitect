using Godot;
using System;
using System.Collections.Generic;
using BiomeArchitect.Biomes;
using BiomeArchitect.Grid;

namespace BiomeArchitect.Generation
{
    public sealed class BiomeSeeder
    {
        private const float MIN_WEIGHT = 0.000001f;
        public IReadOnlyList<BiomeSeedResult> SeedAll
        (
            WorldGrid grid,
            IReadOnlyList<BiomeDef> biomes,
            RandomNumberGenerator rng
        )
        {
            if (grid == null) throw new ArgumentNullException(nameof(grid));
            if (biomes == null) throw new ArgumentNullException(nameof(biomes));
            if (rng == null) throw new ArgumentNullException(nameof(rng));

            List<BiomeSeedResult> results = new List<BiomeSeedResult>(biomes.Count);

            for (int i = 0; i < biomes.Count; i++)
            {
                BiomeDef biome = biomes[i];
                if (biome == null) continue;
                if (!biome.IsValid(out _)) continue;
                if (TryPlaceSeed(grid, biome, rng, out BiomeSeedResult result)) results.Add(result);
            }
            return results;
        }



        private bool TryPlaceSeed
        (
            WorldGrid grid,
            BiomeDef biome,
            RandomNumberGenerator rng,
            out BiomeSeedResult result
        )
        {
            List<GridCell> candidates = CollectCandidates(grid, biome.AllowedRegions);

            if(candidates.Count == 0)
            {
                result = default;
                return false;
            }

            float[] weights = new float[candidates.Count];
            float totalWeight = 0.0f;

            for (int i = 0; i < candidates.Count; i++)
            {
                GridCell cell = candidates[i];
                float y01 = GridYTo01(grid, cell.Y);
                float yBias = ComputeYBias(y01, biome.PreferredYMin01, biome.PreferredYMax01);
                float edgeBias = ComputeEdgeBias01(grid, cell.X, biome.EdgeBiasStrength01);
                float baseRand = rng.RandfRange(0.0f, 1.0f);
                float combined = baseRand;

                combined += 0.75f * yBias;
                combined += 0.75f * edgeBias;
                combined *= biome.BaseWeight;

                if (combined < MIN_WEIGHT) combined = MIN_WEIGHT;

                weights[i] = combined;
                totalWeight += combined;
            }

            int chosenIndex = PickWeightedIndex(weights, totalWeight, rng);
            GridCell chosen = candidates[chosenIndex];

            bool assigned = chosen.TryAssignBiome(biome.BiomeId, isSeed: true);
            if (!assigned)
            {
                result = default;
                return false;
            }

            result = new BiomeSeedResult(biome.BiomeId, chosen.X, chosen.Y, candidates.Count);
            return true;
        }



        private static List<GridCell> CollectCandidates(WorldGrid grid, WorldRegionFlags allowedRegions)
        {
            List<GridCell> candidates = new List<GridCell>(grid.Width * grid.Height / 4);
            for (int y = 0; y < grid.Height; y++)
            {
                for (int x = 0; x < grid.Width; x++)
                {
                    GridCell cell = grid.GetCell(x, y);
                    if (cell.BiomeId != null) continue;
                    if (!IsRegionAllowed(cell.Region, allowedRegions)) continue;
                    candidates.Add(cell);
                }
            }
            return candidates;
        }



        private static bool IsRegionAllowed(WorldRegion region, WorldRegionFlags allowed)
        {
            return region switch
            {
                WorldRegion.Sky => (allowed & WorldRegionFlags.Sky) != 0,
                WorldRegion.Surface => (allowed & WorldRegionFlags.Surface) != 0,
                WorldRegion.Underground => (allowed & WorldRegionFlags.Underground) != 0,
                _ => false
            };
        }



        private static float GridYTo01(WorldGrid grid, int y)
        {
            if (grid.Height <= 1) return 0.0f;
            return (float)y / (grid.Height - 1);
        }



        private static float ComputeYBias(float y01, float preferredMin01, float preferredMax01)
        {
            if (y01 >= preferredMin01 && y01 <= preferredMax01) return 1.0f;
            float dist = 0.0f;
            if (y01 < preferredMin01) dist = preferredMin01 - y01;
            else dist = y01 - preferredMax01;
            float bias = 1.0f - Mathf.Clamp(dist, 0.0f, 1.0f);
            return bias;
        }



        private static float ComputeEdgeBias01(WorldGrid grid, int x, float strength01)
        {
            if (strength01 <= 0.0f) return 0.0f;
            if (grid.Width <= 1) return 0.0f;

            int distLeft = x;
            int distRight = (grid.Width - 1) - x;
            int distToEdge = Mathf.Min(distLeft, distRight);
            float maxDist = (grid.Width - 1) * 0.5f;
            float dist01 = maxDist <= 0.0f ? 0.0f : Mathf.Clamp((float)distToEdge / maxDist, 0.0f, 1.0f);
            float edgeBias = 1.0f - dist01;
            float exponent = Mathf.Lerp(1.0f, 6.0f, Mathf.Clamp(strength01, 0.0f, 1.0f));
            return Mathf.Pow(edgeBias, exponent);
        }



        private static int PickWeightedIndex(float[] weights, float totalWeight, RandomNumberGenerator rng)
        {
            if (totalWeight <= 0.0f || float.IsNaN(totalWeight) || float.IsInfinity(totalWeight))
            {
                return rng.RandiRange(0, weights.Length - 1);
            }
            float roll = rng.RandfRange(0.0f, totalWeight);
            float running = 0.0f;

            for (int i = 0; i < weights.Length; i++)
            {
                running += weights[i];
                if (roll <= running) return i;
            }
            return weights.Length - 1;
        }
    }
}