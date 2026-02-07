using Godot;
using BiomeArchitect.Grid;

namespace BiomeArchitect.Generation
{
    public sealed partial class BiomeRuleset : Node
    {
        


        public bool CanClaim(GridCell from, GridCell to)
        {
            if (to.BiomeId != null) return false;
            if (from.Region != to.Region) return false;
            return true;
        }
    }
}