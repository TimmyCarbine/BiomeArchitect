using BiomeArchitect.Grid;

namespace BiomeArchitect.Biomes
{
    public sealed class BiomeDef
    {
        public string BiomeId { get; }
        public WorldRegionFlags AllowedRegions { get; }
        public float BaseWeight { get; }
        public float PreferredYMin01 { get; }
        public float PreferredYMax01 { get; }
        public float EdgeBiasStrength01 { get; }
        public int DebugAltTileId { get; }
        public int MinCells { get; }
        public int TargetCells { get; }
        public float ShapeRoundness01 { get; }
        public float ElongationPenalty01 { get; }

        public BiomeDef(
            string biomeId,
            WorldRegionFlags allowedRegions,
            float baseWeight,
            float preferredYMin01,
            float preferredYMax01,
            float edgeBiasStrength01,
            int debugAltTileId,
            int minCells,
            int targetCells,
            float shapeRoundness01 = 0.6f,
            float elongationPenalty01 = 0.6f
        )
        {
            BiomeId = biomeId;
            AllowedRegions = allowedRegions;
            BaseWeight = baseWeight;
            PreferredYMin01 = preferredYMin01;
            PreferredYMax01 = preferredYMax01;
            EdgeBiasStrength01 = edgeBiasStrength01;
            DebugAltTileId = debugAltTileId;
            MinCells = minCells;
            TargetCells = targetCells;
            ShapeRoundness01 = shapeRoundness01;
            ElongationPenalty01 = elongationPenalty01;
        }

        public bool IsValid(out string error)
        {
            if (string.IsNullOrWhiteSpace(BiomeId))
            {
                error = "BiomeId is empty";
                return false;
            }
            if (AllowedRegions == WorldRegionFlags.None)
            {
                error = "AllowedRegions is none";
                return false;
            }
            if (BaseWeight <= 0.0f)
            {
                error = "BaseWeight must be > 0";
                return false;
            }
            if (PreferredYMin01 < 0.0f || PreferredYMin01 > 1.0f || PreferredYMax01 < 0.0f || PreferredYMax01 > 1.0f)
            {
                error = "PreferredY range must be within 0 - 1";
                return false;
            }
            if (PreferredYMin01 > PreferredYMax01)
            {
                error = "PreferredYMin01 cannot be greater than PreferredYMax01";
                return false;
            }
            if (EdgeBiasStrength01 < 0.0f || EdgeBiasStrength01 > 1.0f)
            {
                error = "EdgeBiasStrength01 must be within 0 - 1";
                return false;
            }
            if (MinCells < 1)
            {
                error = "MinCells must be >= 1";
                return false;
            }
            if (TargetCells < MinCells)
            {
                error = "TargetCells must be >= MinCells";
                return false;
            }
            if (ShapeRoundness01 < 0.0f || ShapeRoundness01 > 1.0f)
            {
                error = "ShapeRoundness01 must be within 0 - 1";
                return false;
            }
            if (ElongationPenalty01 < 0.0f || ElongationPenalty01 > 1.0f)
            {
                error = "ElongationPenalty01 must be within 0 - 1";
                return false;
            }
            error = string.Empty;
            return true;
        }
    }
}