using System;

namespace BiomeArchitect.Grid
{
    [Flags]
    public enum WorldRegionFlags
    {
        None = 0,
        Sky = 1 << 0,
        Surface = 1 << 1,
        Underground = 1 << 2
    }
}