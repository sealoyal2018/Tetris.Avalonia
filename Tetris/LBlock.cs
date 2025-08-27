using System.Collections.Generic;
using System.Linq;

namespace Tetris;

internal class LBlock : BlockBase
{
    private int _currentPositionIndex = 0;

    public readonly List<Position[]> positions = [
        [new Position(0,0), new Position(1,0), new Position(1,1), new Position(1,2)],
        [new Position(0,1), new Position(1,1), new Position(2,1), new Position(2,0)],
        [new Position(0,0), new Position(0,1), new Position(0,2), new Position(1,2)],
        [new Position(0,0), new Position(0,1), new Position(1,0), new Position(2,0)],
    ];


    public override List<Position> GetcurrentPositions()
    {
        return [.. positions[_currentPositionIndex]];
    }

    public override void Rotate()
    {
        _currentPositionIndex = (_currentPositionIndex + 1) % positions.Count;
    }

    public override bool CanRotate(List<Position> currentPositions, int offsetRow, int offsetColumn)
    {
        var pos = positions[_currentPositionIndex];
        var r = pos.Select(v => new Position(v.Row + offsetRow, v.Column + offsetColumn)).ToList();
        var s = r.Intersect(currentPositions);
        return s.Count() < 1;
    }
}
