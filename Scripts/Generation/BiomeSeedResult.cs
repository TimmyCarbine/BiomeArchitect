namespace BiomeArchitect.Generation
{
    public readonly struct BiomeSeedResult
    {
        public string BiomeId { get; }
        public int X { get; }
        public int Y { get; }
        public int CandidateCount { get; }



        public BiomeSeedResult(string biomeId, int x, int y, int candidateCount)
        {
            BiomeId = biomeId;
            X = x;
            Y = y;
            CandidateCount = candidateCount;
        }
    }
}