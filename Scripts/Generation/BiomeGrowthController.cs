using Godot;
using System;
using System.Collections.Generic;
using BiomeArchitect.Biomes;
using BiomeArchitect.Grid;
using System.Data;

namespace BiomeArchitect.Generation
{
    public sealed partial class BiomeGrowthController : Node
    {
        


        private sealed class BiomeState
        {
            public BiomeDef Def { get; } = null!;
            public int CellCount { get; private set; }
            public float MeanX { get; private set; }
            public float MeanY { get; private set; }
            public int MinX { get; private set; }
            public int MaxX { get; private set; }
            public int MinY { get; private set; }
            public int MaxY { get; private set; }

            public readonly HashSet<Vector2I> Frontier = new HashSet<Vector2I>();

            public BiomeState(BiomeDef def)
            {
                Def = def;
                CellCount = 0;
                MeanX = 0;
                MeanY = 0;
                MinX = int.MaxValue;
                MaxX = int.MinValue;
                MinY = int.MaxValue;
                MaxY = int.MinValue;
            }

            public void AddCell(int x, int y)
            {
                float n = CellCount;
                CellCount++;
                float inv = 1.0f / CellCount;
                MeanX = (MeanX * n + x) * inv;
                MeanY = (MeanY * n + y) * inv;
                if (x < MinX) MinX = x;
                if (x > MaxX) MaxX = x;
                if (y < MinY) MinY = y;
                if (y > MaxY) MaxY = y;
            }

            public float Pressure01()
            {
                if (CellCount < Def.MinCells) return 1.0f;
                if (CellCount >= Def.TargetCells) return 0f;

                float remaining = Def.TargetCells - CellCount;
                float denom = Mathf.Max(1.0f, Def.TargetCells);
                return Mathf.Clamp(remaining / denom, 0f, 1.0f);
            }
        }



        private readonly Dictionary<string, BiomeState> _stateByBiomeId = new Dictionary<string, BiomeState>(StringComparer.Ordinal);
        private int _step;
        public int StepIndex => _step;




        public void InitialiseFromSeeds(WorldGrid grid)
        {
            _stateByBiomeId.Clear();
            _step = 0;
            var defs = BiomeDefs.All;
            for (int i = 0; i < defs.Count; i++)
            {
                BiomeDef def = defs[i];
                if (!def.IsValid(out _)) continue;
                _stateByBiomeId[def.BiomeId] = new BiomeState(def);
            }

            for (int y = 0; y < grid.Height; y++)
            {
                for (int x = 0; x < grid.Width; x++)
                {
                    GridCell cell = grid.GetCell(x, y);
                    if (cell.BiomeId == null) continue;
                    if (_stateByBiomeId.TryGetValue(cell.BiomeId, out BiomeState? st))
                    {
                        st.AddCell(x, y);
                    }
                }
            }
            RebuildAllFrontiers(grid);
        }



        public bool StepOnce(WorldGrid grid, BiomeRuleset rules, RandomNumberGenerator rng)
        {
            ArgumentNullException.ThrowIfNull(grid);
            ArgumentNullException.ThrowIfNull(rules);
            ArgumentNullException.ThrowIfNull(rng);

            bool anyEmpty = AnyEmptyCells(grid);

            List<(string biomeId, Vector2I from, Vector2I to, float score)> proposals =
                new List<(string biomeId, Vector2I from, Vector2I to, float score)>(_stateByBiomeId.Count);

            bool anyPressureProposal = false;

            foreach (var kvp in _stateByBiomeId)
            {
                BiomeState st = kvp.Value;
                if (st.CellCount <= 0f) continue;
                float pressure = st.Pressure01();
                if (pressure <= 0f) continue;
                if (TryFindBestExpansion(grid, rules, st, rng, out var prop))
                {
                    proposals.Add(prop);
                    anyPressureProposal = true;
                }
            }

            if (anyEmpty && !anyPressureProposal)
            {
                if (anyEmpty)
                {
                    if (TryApplyForceFill(grid))
                    {
                        RebuildAllFrontiers(grid);
                        _step++;
                        return true;
                    }
                }

                proposals.Clear();

                foreach (var kvp in _stateByBiomeId)
                {
                    BiomeState st = kvp.Value;
                    if (st.CellCount <= 0) continue;
                    if (TryFindBestExpansion(grid, rules, st, rng, out var prop))
                    {
                        proposals.Add(prop);
                    }
                }
            }

            if (proposals.Count == 0) return false;

            Dictionary<Vector2I, (string biomeId, Vector2I from, float score)> chosenByTarget = 
                new Dictionary<Vector2I, (string biomeId, Vector2I from, float score)>();

            for (int i = 0; i < proposals.Count; i++)
            {
                var p = proposals[i];
                if (!chosenByTarget.TryGetValue(p.to, out var existing))
                {
                    chosenByTarget[p.to] = (p.biomeId, p.from, p.score);
                    continue;
                }
                if (p.score > existing.score)
                {
                    chosenByTarget[p.to] = (p.biomeId, p.from, p.score);
                }
                else if (Mathf.IsEqualApprox(p.score, existing.score))
                {
                    if (rng.Randf() < 0.5f) chosenByTarget[p.to] = (p.biomeId, p.from, p.score);
                }
            }

            foreach (var kvp in chosenByTarget)
            {
                Vector2I toPos = kvp.Key;
                string biomeId = kvp.Value.biomeId;

                GridCell toCell = grid.GetCell(toPos.X, toPos.Y);
                if (toCell.BiomeId != null) continue;

                bool ok = toCell.TryAssignBiome(biomeId, isSeed: false);
                if (!ok) continue;
                if (_stateByBiomeId.TryGetValue(biomeId, out BiomeState? st))
                {
                    st.AddCell(toPos.X, toPos.Y);
                }
            }

            RebuildAllFrontiers(grid);
            _step++;
            return true;
        }



        private static bool AnyEmptyCells(WorldGrid grid)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                for (int x = 0; x < grid.Width; x++)
                {
                    if (grid.GetCell(x, y).BiomeId == null) return true;
                }
            }
            return false;
        }



        private void RebuildAllFrontiers(WorldGrid grid)
        {
            foreach (var kvp in _stateByBiomeId)
            {
                kvp.Value.Frontier.Clear();
            }

            for (int y = 0; y < grid.Height; y++)
            {
                for (int x = 0; x < grid.Width; x++)
                {
                    GridCell cell = grid.GetCell(x, y);
                    if (cell.BiomeId == null) continue;
                    if (!_stateByBiomeId.TryGetValue(cell.BiomeId, out BiomeState? st)) continue;

                    foreach (Vector2I nPos in WorldGridNeighbours.CardinalPositions(x, y))
                    {
                        if (!grid.InBounds(nPos.X, nPos.Y)) continue;
                        GridCell n = grid.GetCell(nPos.X, nPos.Y);
                        if (n.BiomeId != null) continue;
                        if (n.Region != cell.Region) continue;
                        st.Frontier.Add(new Vector2I(x, y));
                        break;
                    }
                }
            }
        }



        private bool TryFindBestExpansion(
            WorldGrid grid,
            BiomeRuleset rules,
            BiomeState st,
            RandomNumberGenerator rng,
            out (string biomeId, Vector2I from, Vector2I to, float score) proposal
        )
        {
            proposal = default;

            if (st.Frontier.Count == 0) return false;

            float bestScore = float.NegativeInfinity;
            Vector2I bestFrom = default;
            Vector2I bestTo = default;
            float pressure = st.Pressure01();

            foreach (Vector2I fromPos in st.Frontier)
            {
                GridCell fromCell = grid.GetCell(fromPos.X, fromPos.Y);
                foreach (Vector2I toPos in WorldGridNeighbours.CardinalPositions(fromPos.X, fromPos.Y))
                {
                    if (!grid.InBounds(toPos.X, toPos.Y)) continue;
                    GridCell toCell = grid.GetCell(toPos.X, toPos.Y);
                    if (!rules.CanClaim(fromCell, toCell)) continue;

                    float score = ScoreCandidate(grid, st, fromPos, toPos, pressure, rng);
                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestFrom = fromPos;
                        bestTo = toPos;
                    }
                }
            }

            if (bestScore == float.NegativeInfinity) return false;
            proposal = (st.Def.BiomeId, bestFrom, bestTo, bestScore);
            return true;
        }



        private static float ScoreCandidate(
            WorldGrid grid,
            BiomeState st,
            Vector2I fromPos,
            Vector2I toPos,
            float pressure01,
            RandomNumberGenerator rng
        )
        {
            float score = 0f;
            score += 10.0f * pressure01;
            int sameBiomeNeighbours = 0;
            foreach (Vector2I nPos in WorldGridNeighbours.CardinalPositions(toPos.X, toPos.Y))
            {
                if (!grid.InBounds(nPos.X, nPos.Y)) continue;
                GridCell n = grid.GetCell(nPos.X, nPos.Y);
                if (n.BiomeId == st.Def.BiomeId) sameBiomeNeighbours++;
            }

            score += Mathf.Lerp(0.5f, 3.0f, st.Def.ShapeRoundness01) * sameBiomeNeighbours;
            float dx = toPos.X - st.MeanX;
            float dy = toPos.Y - st.MeanY;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            score -= 0.15f * dist;

            int nextMinX = Mathf.Min(st.MinX, toPos.X);
            int nextMaxX = Mathf.Max(st.MaxX, toPos.X);
            int nextMinY = Mathf.Min(st.MinY, toPos.Y);
            int nextMaxY = Mathf.Max(st.MaxY, toPos.Y);

            int w = Mathf.Max(1, nextMaxX - nextMinX + 1);
            int h = Mathf.Max(1, nextMaxY - nextMinY + 1);

            float ratio = w >= h ? (float)w / h : (float)h / w;
            float elongPenalty = (ratio - 1.0f);

            score -= Mathf.Lerp(0f, 2.5f, st.Def.ElongationPenalty01) * elongPenalty;
            score += rng.RandfRange(-0.05f, 0.05f);
            return score;
        }



        private bool TryApplyForceFill(WorldGrid grid)
        {
            bool anyFilled = false;
            
            for (int y = 0; y < grid.Height; y++)
            {
                for (int x = 0; x < grid.Width; x++)
                {
                    GridCell cell = grid.GetCell(x, y);
                    if (cell.BiomeId != null) continue;

                    string? uniqueBiomeId = null;
                    int count = 0;

                    foreach (Vector2I nPos in WorldGridNeighbours.CardinalPositions(x, y))
                    {
                        if (!grid.InBounds(nPos.X, nPos.Y)) continue;
                        GridCell n = grid.GetCell(nPos.X, nPos.Y);

                        if (n.BiomeId == null) continue;
                        if (n.Region != cell.Region) continue;

                        if (uniqueBiomeId == null)
                        {
                            uniqueBiomeId = n.BiomeId;
                            count = 1;
                        }
                        else if (!string.Equals(uniqueBiomeId, n.BiomeId, StringComparison.Ordinal))
                        {
                            count++;
                            break;
                        }
                    }

                    if (count == 1 && uniqueBiomeId != null)
                    {
                        bool ok = cell.TryAssignBiome(uniqueBiomeId, isSeed: false);
                        if (ok)
                        {
                            if (_stateByBiomeId.TryGetValue(uniqueBiomeId, out BiomeState? st))
                            {
                                st.AddCell(x, y);
                            }
                            anyFilled = true;
                            return true;
                        }
                    }
                }
            }

            return anyFilled;
        }
    }
}