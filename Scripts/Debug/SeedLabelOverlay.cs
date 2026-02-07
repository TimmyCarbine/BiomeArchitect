using Godot;
using System.Collections.Generic;
using BiomeArchitect.Grid;

namespace BiomeArchitect.Debug
{
    public sealed partial class SeedLabelOverlay : Node2D
    {
        [Export] private TileMapLayer _referenceLayer = null!;
        [Export] private bool _showLabels = true;

        private readonly List<Label> _labels = new List<Label>();

        public void Rebuild(WorldGrid grid)
        {
            ClearLabels();
            
            if (!_showLabels) return;

            for (int y = 0; y <grid.Height; y++)
            {
                for (int x = 0; x < grid.Width; x++)
                {
                    GridCell cell = grid.GetCell(x, y);
                    if (!cell.IsSeed || cell.BiomeId == null) continue;

                    Label label = new Label();
                    label.Text = cell.BiomeId;
                    label.Scale = new Vector2(0.7f, 0.7f);
                    label.Modulate = Colors.White;

                    Vector2 worldPos = _referenceLayer.MapToLocal(new Vector2I(x, y));
                    label.Position = worldPos + new Vector2(2, -2);

                    AddChild(label);
                    _labels.Add(label);
                }
            }
        }



        private void ClearLabels()
        {
            for (int i = 0; i < _labels.Count; i++)
            {
                if (IsInstanceValid(_labels[i])) _labels[i].QueueFree();
            }
            _labels.Clear();
        }
    }
}