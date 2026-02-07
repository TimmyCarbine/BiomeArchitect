using Godot;
using BiomeArchitect.Grid;
using System.Collections.Generic;
using BiomeArchitect.Biomes;
using BiomeArchitect.Generation;
using BiomeArchitect.Debug;

namespace BiomeArchitect.Core
{
    public sealed partial class WorldController : Node
    {
        [Export] private BiomeDebugRenderer _debugRenderer = null!;
        [Export] private SeedLabelOverlay _seedLabelOverlay = null!;
        [Export] private BiomeGrowthController _biomeGrowthController = null!;
        [Export] private BiomeRuleset _biomeRuleset = null!;
        [Export] private int _gridWidth = 256;
        [Export] private int _gridHeight = 128;
        [Export] private int _skyRows = 24;
        [Export] private int _surfaceRows = 6;
        [Export] private int _seed = 12345;

        public int StepCount = 0;
        public WorldGrid WorldGrid { get; private set; } = null!;
        private RandomNumberGenerator _rng = null!;



        public override void _Ready()
        {
            GenerateWorld();
        }



        private void GenerateWorld()
        {
            WorldGrid = new WorldGrid
            (
                width: _gridWidth,
                height: _gridHeight,
                skyRows: _skyRows,
                surfaceRows: _surfaceRows
            );

            GD.Print($"WorldGrid created: {_gridWidth} x {_gridHeight}");
            _rng = new RandomNumberGenerator();
            _rng.Seed = (ulong)_seed;

            IReadOnlyList<BiomeDef> biomes = BiomeDefs.All;

            BiomeSeeder seeder = new BiomeSeeder();
            var results = seeder.SeedAll(WorldGrid, biomes, _rng);

            for (int i = 0; i < results.Count; i++)
            {
                var r = results[i];
                GD.Print($"Seeded {r.BiomeId} at ({r.X}, {r.Y}) from {r.CandidateCount} candidates");
            }

            StepCount++;
            _biomeGrowthController.InitialiseFromSeeds(WorldGrid);

            _debugRenderer.RenderAll(WorldGrid);
            _seedLabelOverlay.Rebuild(WorldGrid);
        }



        public void RegenerateWorld()
        {
            StepCount = 0;
            GenerateWorld();
        }



        public void StepBiomeGrowth()
        {
            bool changed = _biomeGrowthController.StepOnce(WorldGrid, _biomeRuleset, _rng);

            if (changed)
            {
                StepCount++;
                _debugRenderer.RenderAll(WorldGrid);
                _seedLabelOverlay.Rebuild(WorldGrid);
                GD.Print($"Step: {StepCount}");
            }
            else
            {
                GD.Print("No more growth possible.");
            }
        }
    }
}