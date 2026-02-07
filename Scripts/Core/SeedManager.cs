using Godot;

namespace BiomeArchitect.Core
{
    public sealed partial class SeedManager : Node
    {
        [Export] private int _seed = 12345;

        public int Seed => _seed;



        public void SetSeed(int seed)
        {
            _seed = seed;
        }



        public RandomNumberGenerator CreateRng()
        {
            RandomNumberGenerator rng = new RandomNumberGenerator();
            rng.Seed = (ulong)_seed;
            return rng;
        }
    }
}