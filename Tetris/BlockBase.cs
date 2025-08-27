using Avalonia.Controls;
using System.Collections.Generic;
using System.Linq;

namespace Tetris;
internal abstract class BlockBase
{
    protected const double side = 20;
    public virtual int Length => 3;

    public abstract bool CanRotate(List<Position> currentPositions, int offsetRow, int offsetColumn);
    public abstract void Rotate();
    public abstract List<Position> GetcurrentPositions();

    public bool IsCoincide(IReadOnlyList<Position> containerPositions, Position offset)
    {
        var pos = GetcurrentPositions();
        var r = pos.Select(v => new Position(v.Row + offset.Row, v.Column + offset.Column)).ToList();
        var s = r.Intersect(containerPositions);
        return s.Any();
    }

}
