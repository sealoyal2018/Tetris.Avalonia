using Avalonia.Threading;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Tetris;
internal class BlockService
{
    private readonly GameContainer _container;
    private readonly DispatcherTimer _timer; // 下滑
    private readonly Dictionary<BlockKind, BlockBase> _blocks = new()
    {
        { BlockKind.T, new TBlock() },
        { BlockKind.L, new LBlock() },
        { BlockKind.Z, new ZBlock() },
        { BlockKind.O, new OBlock() },
        { BlockKind.I, new IBlock() },
    };
    private BlockKind _currentKind;

    public Position Offset { get; private set; }
    public event PositionChangedEventHandler? PositionChanged;
    public event BlockFinashedEventHandler? BlockFinished;

    public BlockService(GameContainer container)
    {
        _container = container;
        Offset = new Position(0, 4);
        _currentKind = BlockKind.T;
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(500)
        };

        _timer.Tick += _timer_Tick;
    }

    private void _timer_Tick(object? sender, EventArgs e)
    {
        MoveDown();
    }

    public void Start()
    {
        _timer.Start();
    }

    public void Stop()
    {
        _timer.Stop();
    }

    public void MoveDown()
    {
        if (!_timer.IsEnabled)
            return;
        var block = _blocks[_currentKind];
        var pos = block.GetcurrentPositions();
        var maxRow = pos.Select(v => v.Row).Max();
        if (Offset.Row + maxRow + 1 >= _container.RowCount)
        {
            // 到底了
            RaiseBlockFinished();
            Offset = new Position(0, 4);
            _currentKind = (BlockKind)new Random().Next(0, Enum.GetValues<BlockKind>().Length);
            RaisePositionChanged();
            return;
        }

        if (block.IsCoincide(_container.Positions, new Position(Offset.Row + 1, Offset.Column)))
        {
            // 到底了
            RaiseBlockFinished();
            _currentKind = (BlockKind)new Random().Next(0, Enum.GetValues<BlockKind>().Length);
            Offset = new Position(0, 4);
            RaisePositionChanged();
            return;
        }


        Offset = Offset.WithRow(Offset.Row + 1);
        RaisePositionChanged();
    }

    public void MoveLeft()
    {
        if (!_timer.IsEnabled)
            return;
        var block = _blocks[_currentKind];
        var pos = block.GetcurrentPositions();
        var minColumn = pos.Select(v => v.Column).Min();
        if (Offset.Column - minColumn - 1 < 0)
        {
            return;
        }

        if (block.IsCoincide(_container.Positions, new Position(Offset.Row, Offset.Column - 1)))
        {
            return;
        }

        Offset = Offset.WithColumn(Offset.Column - 1);
        RaisePositionChanged();
    }

    public void MoveRight()
    {
        if (!_timer.IsEnabled)
            return;
        var block = _blocks[_currentKind];
        var pos = block.GetcurrentPositions();
        var maxColumn = pos.Select(v => v.Column).Max();
        if (Offset.Column + maxColumn + 1 >= _container.ColumnCount)
        {
            return;
        }

        if (block.IsCoincide(_container.Positions, new Position(Offset.Row, Offset.Column + 1)))
        {
            return;
        }

        Offset = Offset.WithColumn(Offset.Column + 1);
        RaisePositionChanged();
    }

    public void MoveRotate()
    {
        if (!_timer.IsEnabled)
            return;
        var block = _blocks[_currentKind];

        if (_container.Positions.Count < 1 || block.CanRotate([.. _container.Positions], Offset.Row, Offset.Column)) ;
        {
            block.Rotate();
            RaisePositionChanged();
        }
    }

    private void RaisePositionChanged()
    {
        if (!_timer.IsEnabled)
            return;

        var block = _blocks[_currentKind];
        var pos = block.GetcurrentPositions();
        var result = pos.Select(v => new Position(v.Row + Offset.Row, v.Column + Offset.Column)).ToList();
        PositionChanged?.Invoke(this, new PositionEventArgs(result));
    }

    private void RaiseBlockFinished()
    {
        var block = _blocks[_currentKind];
        var pos = block.GetcurrentPositions();
        var result = pos.Select(v => new Position(v.Row + Offset.Row, v.Column + Offset.Column)).ToList();
        BlockFinished?.Invoke(this, new PositionEventArgs(result));
    }
}



public delegate void PositionChangedEventHandler(object sender, PositionEventArgs e);

public class PositionEventArgs(List<Position> positions) : EventArgs
{
    public IReadOnlyList<Position> Positions => positions;
}


public delegate void BlockFinashedEventHandler(object sender, PositionEventArgs e);

