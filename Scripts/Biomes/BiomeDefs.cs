using System.Collections.Generic;
using BiomeArchitect.Grid;

namespace BiomeArchitect.Biomes
{
    public static class BiomeDefs
    {
        // Region Y01 bands for a 128-high grid:
        // Sky:        y = 0..23   => ~0.00..0.18
        // Surface:    y = 24..29  => ~0.19..0.23
        // Underground:y = 30..127 => ~0.24..1.00

        // === SURFACE (1536 cells total; 10 biomes => ~150 avg) ===
        // Common “backbone” biomes get bigger targets & higher weight.
        // Rare/special biomes get smaller targets & higher edge bias.

        public static readonly BiomeDef Prairie = new BiomeDef(
            biomeId: "Prairie",
            allowedRegions: WorldRegionFlags.Surface,
            baseWeight: 4.0f,                    // common
            preferredYMin01: 0.19f,
            preferredYMax01: 0.23f,
            edgeBiasStrength01: 0.10f,
            debugAltTileId: 30,
            minCells: 160,
            targetCells: 260,
            shapeRoundness01: 0.55f,
            elongationPenalty01: 0.55f
        );

        public static readonly BiomeDef TemperateForest = new BiomeDef(
            biomeId: "TemperateForest",
            allowedRegions: WorldRegionFlags.Surface,
            baseWeight: 3.8f,                    // common
            preferredYMin01: 0.19f,
            preferredYMax01: 0.23f,
            edgeBiasStrength01: 0.10f,
            debugAltTileId: 31,
            minCells: 150,
            targetCells: 240,
            shapeRoundness01: 0.60f,
            elongationPenalty01: 0.60f
        );

        public static readonly BiomeDef Meadow = new BiomeDef(
            biomeId: "Meadow",
            allowedRegions: WorldRegionFlags.Surface,
            baseWeight: 3.4f,                    // common-ish
            preferredYMin01: 0.19f,
            preferredYMax01: 0.23f,
            edgeBiasStrength01: 0.15f,
            debugAltTileId: 37,
            minCells: 120,
            targetCells: 200,
            shapeRoundness01: 0.60f,
            elongationPenalty01: 0.60f
        );

        public static readonly BiomeDef SandyDesert = new BiomeDef(
            biomeId: "SandyDesert",
            allowedRegions: WorldRegionFlags.Surface,
            baseWeight: 2.6f,                    // less common
            preferredYMin01: 0.19f,
            preferredYMax01: 0.23f,
            edgeBiasStrength01: 0.35f,           // deserts often feel “edge-ish”
            debugAltTileId: 32,
            minCells: 110,
            targetCells: 180,
            shapeRoundness01: 0.45f,             // allow more stretched dunes
            elongationPenalty01: 0.45f
        );

        public static readonly BiomeDef ConiferiousForest = new BiomeDef(
            biomeId: "ConiferiousForest",
            allowedRegions: WorldRegionFlags.Surface,
            baseWeight: 2.3f,                    // less common
            preferredYMin01: 0.19f,
            preferredYMax01: 0.23f,
            edgeBiasStrength01: 0.25f,
            debugAltTileId: 36,
            minCells: 100,
            targetCells: 160,
            shapeRoundness01: 0.55f,
            elongationPenalty01: 0.65f
        );

        public static readonly BiomeDef RollingTundra = new BiomeDef(
            biomeId: "RollingTundra",
            allowedRegions: WorldRegionFlags.Surface,
            baseWeight: 2.0f,                    // uncommon
            preferredYMin01: 0.19f,
            preferredYMax01: 0.23f,
            edgeBiasStrength01: 0.30f,
            debugAltTileId: 33,
            minCells: 95,
            targetCells: 150,
            shapeRoundness01: 0.50f,
            elongationPenalty01: 0.60f
        );

        public static readonly BiomeDef GlacialPlains = new BiomeDef(
            biomeId: "GlacialPlains",
            allowedRegions: WorldRegionFlags.Surface,
            baseWeight: 1.4f,                    // rare
            preferredYMin01: 0.19f,
            preferredYMax01: 0.23f,
            edgeBiasStrength01: 0.65f,           // rare surface biomes toward edges
            debugAltTileId: 38,
            minCells: 80,
            targetCells: 120,
            shapeRoundness01: 0.55f,
            elongationPenalty01: 0.70f
        );

        public static readonly BiomeDef CoralReef = new BiomeDef(
            biomeId: "CoralReef",
            allowedRegions: WorldRegionFlags.Surface,
            baseWeight: 1.2f,                    // rare
            preferredYMin01: 0.19f,
            preferredYMax01: 0.23f,
            edgeBiasStrength01: 0.80f,           // push to edges
            debugAltTileId: 34,
            minCells: 60,
            targetCells: 90,
            shapeRoundness01: 0.70f,             // compact “patch”
            elongationPenalty01: 0.75f
        );

        public static readonly BiomeDef Oasis = new BiomeDef(
            biomeId: "Oasis",
            allowedRegions: WorldRegionFlags.Surface,
            baseWeight: 0.9f,                    // very rare
            preferredYMin01: 0.19f,
            preferredYMax01: 0.23f,
            edgeBiasStrength01: 0.90f,           // “special” -> strongly edge-biased
            debugAltTileId: 35,
            minCells: 40,
            targetCells: 60,
            shapeRoundness01: 0.85f,             // small, round pocket
            elongationPenalty01: 0.85f
        );

        public static readonly BiomeDef PlasmaFields = new BiomeDef(
            biomeId: "PlasmaFields",
            allowedRegions: WorldRegionFlags.Surface,
            baseWeight: 0.8f,                    // very rare
            preferredYMin01: 0.19f,
            preferredYMax01: 0.23f,
            edgeBiasStrength01: 0.75f,
            debugAltTileId: 39,
            minCells: 45,
            targetCells: 70,
            shapeRoundness01: 0.65f,
            elongationPenalty01: 0.65f
        );



        // === SKY (6144 cells total; 5 biomes => ~1229 avg) ===
        // Sky biomes tend to be big, blobby, with stronger roundness.

        public static readonly BiomeDef SkyMeadow = new BiomeDef(
            biomeId: "SkyMeadow",
            allowedRegions: WorldRegionFlags.Sky,
            baseWeight: 3.0f,                    // common sky
            preferredYMin01: 0.00f,
            preferredYMax01: 0.18f,
            edgeBiasStrength01: 0.15f,
            debugAltTileId: 10,
            minCells: 900,
            targetCells: 1500,
            shapeRoundness01: 0.75f,
            elongationPenalty01: 0.70f
        );

        public static readonly BiomeDef CloudForest = new BiomeDef(
            biomeId: "CloudForest",
            allowedRegions: WorldRegionFlags.Sky,
            baseWeight: 2.4f,                    // common-ish
            preferredYMin01: 0.02f,
            preferredYMax01: 0.18f,
            edgeBiasStrength01: 0.20f,
            debugAltTileId: 11,
            minCells: 800,
            targetCells: 1300,
            shapeRoundness01: 0.78f,
            elongationPenalty01: 0.72f
        );

        public static readonly BiomeDef ThunderstormFields = new BiomeDef(
            biomeId: "ThunderstormFields",
            allowedRegions: WorldRegionFlags.Sky,
            baseWeight: 1.8f,                    // uncommon
            preferredYMin01: 0.00f,
            preferredYMax01: 0.16f,
            edgeBiasStrength01: 0.30f,
            debugAltTileId: 12,
            minCells: 700,
            targetCells: 1100,
            shapeRoundness01: 0.70f,
            elongationPenalty01: 0.65f
        );

        public static readonly BiomeDef RainbowArchipelago = new BiomeDef(
            biomeId: "RainbowArchipelago",
            allowedRegions: WorldRegionFlags.Sky,
            baseWeight: 1.2f,                    // rare
            preferredYMin01: 0.00f,
            preferredYMax01: 0.14f,              // higher/upper sky feel
            edgeBiasStrength01: 0.55f,           // rare -> edge biased
            debugAltTileId: 13,
            minCells: 650,
            targetCells: 1000,
            shapeRoundness01: 0.80f,
            elongationPenalty01: 0.75f
        );

        public static readonly BiomeDef AstralPlane = new BiomeDef(
            biomeId: "AstralPlane",
            allowedRegions: WorldRegionFlags.Sky,
            baseWeight: 0.7f,                    // very rare but still substantial if present
            preferredYMin01: 0.00f,
            preferredYMax01: 0.12f,              // pushed “highest”
            edgeBiasStrength01: 0.65f,
            debugAltTileId: 14,
            minCells: 800,
            targetCells: 1244,
            shapeRoundness01: 0.85f,
            elongationPenalty01: 0.80f
        );



        // === UNDERGROUND (25088 cells total; 12 biomes => ~2091 avg) ===
        // Underground biomes vary a lot. Some are compact, some are elongated (rivers/tubes/tunnels).

        public static readonly BiomeDef CrystalCaverns = new BiomeDef(
            biomeId: "CrystalCaverns",
            allowedRegions: WorldRegionFlags.Underground,
            baseWeight: 2.2f,                    // fairly common
            preferredYMin01: 0.55f,
            preferredYMax01: 0.95f,
            edgeBiasStrength01: 0.10f,
            debugAltTileId: 60,
            minCells: 1500,
            targetCells: 2400,
            shapeRoundness01: 0.70f,
            elongationPenalty01: 0.75f
        );

        public static readonly BiomeDef MushroomCaves = new BiomeDef(
            biomeId: "MushroomCaves",
            allowedRegions: WorldRegionFlags.Underground,
            baseWeight: 2.0f,
            preferredYMin01: 0.35f,
            preferredYMax01: 0.85f,
            edgeBiasStrength01: 0.10f,
            debugAltTileId: 61,
            minCells: 1400,
            targetCells: 2200,
            shapeRoundness01: 0.70f,
            elongationPenalty01: 0.70f
        );

        public static readonly BiomeDef AbyssalForest = new BiomeDef(
            biomeId: "AbyssalForest",
            allowedRegions: WorldRegionFlags.Underground,
            baseWeight: 1.6f,
            preferredYMin01: 0.60f,
            preferredYMax01: 1.00f,              // deeper
            edgeBiasStrength01: 0.20f,
            debugAltTileId: 66,
            minCells: 1700,
            targetCells: 2700,
            shapeRoundness01: 0.72f,
            elongationPenalty01: 0.70f
        );

        public static readonly BiomeDef UndergroundOcean = new BiomeDef(
            biomeId: "UndergroundOcean",
            allowedRegions: WorldRegionFlags.Underground,
            baseWeight: 1.2f,                    // rarer but big “feature”
            preferredYMin01: 0.70f,
            preferredYMax01: 1.00f,
            edgeBiasStrength01: 0.15f,
            debugAltTileId: 69,
            minCells: 1800,
            targetCells: 3000,
            shapeRoundness01: 0.80f,
            elongationPenalty01: 0.80f
        );

        public static readonly BiomeDef SubterraineanSwamp = new BiomeDef(
            biomeId: "SubterraineanSwamp",
            allowedRegions: WorldRegionFlags.Underground,
            baseWeight: 1.6f,
            preferredYMin01: 0.55f,
            preferredYMax01: 0.95f,
            edgeBiasStrength01: 0.10f,
            debugAltTileId: 63,
            minCells: 1400,
            targetCells: 2100,
            shapeRoundness01: 0.75f,
            elongationPenalty01: 0.70f
        );

        public static readonly BiomeDef ToxicCaverns = new BiomeDef(
            biomeId: "ToxicCaverns",
            allowedRegions: WorldRegionFlags.Underground,
            baseWeight: 1.1f,                    // rare-ish
            preferredYMin01: 0.65f,
            preferredYMax01: 1.00f,
            edgeBiasStrength01: 0.20f,
            debugAltTileId: 64,
            minCells: 1300,
            targetCells: 2000,
            shapeRoundness01: 0.65f,
            elongationPenalty01: 0.70f
        );

        public static readonly BiomeDef SulphurPits = new BiomeDef(
            biomeId: "SulphurPits",
            allowedRegions: WorldRegionFlags.Underground,
            baseWeight: 1.1f,                    // rare-ish
            preferredYMin01: 0.70f,
            preferredYMax01: 1.00f,
            edgeBiasStrength01: 0.20f,
            debugAltTileId: 68,
            minCells: 1300,
            targetCells: 1900,
            shapeRoundness01: 0.60f,
            elongationPenalty01: 0.70f
        );

        public static readonly BiomeDef DarkDesert = new BiomeDef(
            biomeId: "DarkDesert",
            allowedRegions: WorldRegionFlags.Underground,
            baseWeight: 1.2f,                    // rare-ish
            preferredYMin01: 0.65f,
            preferredYMax01: 1.00f,
            edgeBiasStrength01: 0.25f,
            debugAltTileId: 71,
            minCells: 1400,
            targetCells: 2000,
            shapeRoundness01: 0.55f,
            elongationPenalty01: 0.60f
        );

        public static readonly BiomeDef FrozenTundra = new BiomeDef(
            biomeId: "FrozenTundra",
            allowedRegions: WorldRegionFlags.Underground,
            baseWeight: 0.9f,                    // rare
            preferredYMin01: 0.45f,
            preferredYMax01: 0.80f,
            edgeBiasStrength01: 0.25f,
            debugAltTileId: 62,
            minCells: 1300,
            targetCells: 1900,
            shapeRoundness01: 0.70f,
            elongationPenalty01: 0.75f
        );

        public static readonly BiomeDef LavaTubes = new BiomeDef(
            biomeId: "LavaTubes",
            allowedRegions: WorldRegionFlags.Underground,
            baseWeight: 1.0f,                    // uncommon
            preferredYMin01: 0.75f,
            preferredYMax01: 1.00f,              // deep
            edgeBiasStrength01: 0.15f,
            debugAltTileId: 65,
            minCells: 1100,
            targetCells: 1700,
            shapeRoundness01: 0.45f,             // allow long tube shapes
            elongationPenalty01: 0.30f
        );

        public static readonly BiomeDef AetherTunnels = new BiomeDef(
            biomeId: "AetherTunnels",
            allowedRegions: WorldRegionFlags.Underground,
            baseWeight: 0.8f,                    // rare
            preferredYMin01: 0.60f,
            preferredYMax01: 0.95f,
            edgeBiasStrength01: 0.30f,
            debugAltTileId: 67,
            minCells: 1000,
            targetCells: 1600,
            shapeRoundness01: 0.40f,             // tunnel networks can be stringy
            elongationPenalty01: 0.25f
        );

        public static readonly BiomeDef SubterraineanRiver = new BiomeDef(
            biomeId: "SubterraineanRiver",
            allowedRegions: WorldRegionFlags.Underground,
            baseWeight: 0.7f,                    // rare “feature”
            preferredYMin01: 0.70f,
            preferredYMax01: 1.00f,
            edgeBiasStrength01: 0.35f,
            debugAltTileId: 70,
            minCells: 900,
            targetCells: 1600,
            shapeRoundness01: 0.30f,             // deliberately long/branchy
            elongationPenalty01: 0.15f
        );

        public static IReadOnlyList<BiomeDef> All { get; } = new List<BiomeDef>
        {
            Prairie,
            TemperateForest,
            SandyDesert,
            RollingTundra,
            CoralReef,
            Oasis,
            ConiferiousForest,
            Meadow,
            GlacialPlains,
            PlasmaFields,
            SkyMeadow,
            CloudForest,
            ThunderstormFields,
            RainbowArchipelago,
            AstralPlane,
            CrystalCaverns,
            MushroomCaves,
            FrozenTundra,
            SubterraineanSwamp,
            ToxicCaverns,
            LavaTubes,
            AbyssalForest,
            AetherTunnels,
            SulphurPits,
            UndergroundOcean,
            SubterraineanRiver,
            DarkDesert
        };
    }
}
