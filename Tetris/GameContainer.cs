using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Tetris;

internal class GameContainer : Control
{
    private readonly BlockService _blockService;
    private const double side = 20;
    private readonly IAvaloniaList<Position> _positions;

    public int RowCount => 20;
    public int ColumnCount => 10;

    private readonly List<Position> _tempPositions;

    public IReadOnlyList<Position> Positions => _positions;


    public static readonly StyledProperty<int> ScopeProperty
        = AvaloniaProperty.Register<GameContainer, int>(nameof(Scope), 0);
    public int Scope
    {
        get => GetValue(ScopeProperty);
        set => SetValue(ScopeProperty, value);
    }

    public static readonly RoutedEvent<RoutedEventArgs> GameOverEvent =
        RoutedEvent.Register<GameContainer, RoutedEventArgs>(nameof(GameOver), RoutingStrategies.Direct);

    public event EventHandler<RoutedEventArgs> GameOver
    {
        add => AddHandler(GameOverEvent, value);
        remove => RemoveHandler(GameOverEvent, value);
    }


    static GameContainer()
    {
        FocusableProperty.OverrideDefaultValue<GameContainer>(true);
    }

    public GameContainer()
    {
        _tempPositions = new List<Position>();
        _positions = new AvaloniaList<Position>();
        _blockService = new BlockService(this);
        _blockService.PositionChanged += (_, e) =>
        {
            _tempPositions.Clear();
            _tempPositions.AddRange(e.Positions);
            InvalidateMeasure();
        };
        _blockService.BlockFinished += (_, e) =>
        {
            _positions.AddRange(e.Positions);
            _tempPositions.Clear();
            EliminateBlock();
            var count = 0;
            foreach (var r in Enumerable.Range(0, RowCount))
            {
                foreach (var c in Enumerable.Range(0, ColumnCount))
                {
                    var p = new Position(r, c);
                    if (Positions.Contains(p))
                    {
                        count += 1;
                        break;
                    }
                }
            }
            if (count >= RowCount)
            {
                _blockService.Stop();
                RaiseEvent(new RoutedEventArgs(GameOverEvent));
            }
            InvalidateMeasure();
        };

        _positions.CollectionChanged += (_, e) =>
        {
            InvalidateMeasure();
        };
        VisualChildren.Clear();
        //foreach (var r in Enumerable.Range(0, RowCount))
        //{
        //    foreach (var c in Enumerable.Range(0, ColumnCount))
        //    {
        //        var cell = new Cell();
        //        this.VisualChildren.Add(cell);
        //    }
        //}
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyModifiers == KeyModifiers.None)
        {
            if (e.Key == Key.Up)
            {
                _blockService.MoveRotate();
                e.Handled = true;
                return;
            }
            if (e.Key == Key.Down)
            {
                _blockService.MoveDown();
                e.Handled = true;
                return;
            }
            if (e.Key == Key.Left)
            {
                _blockService.MoveLeft();
                e.Handled = true;
                return;
            }
            if (e.Key == Key.Right)
            {
                _blockService.MoveRight();
                e.Handled = true;
                return;
            }
            if (e.Key == Key.Space)
            {
                _blockService.Start();
                e.Handled = true;
                return;
            }
        }


        base.OnKeyDown(e);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var magin = 5;
        //return new Size(ColumnCount * (10 + magin), RowCount * (10 + magin));
        return base.MeasureOverride(availableSize);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        //var magin = 5;
        //var col = 0;
        //var row = 0;

        //foreach (Cell cell in VisualChildren)
        //{
        //    cell.Arrange(new Rect(new Point((side + magin) * col, (side + magin) * row), new Size(side, side)));
        //    if (row == 2 && (col is 4 or 5 or 6))
        //    {
        //        cell.IsSelected = true;
        //    }
        //    if (row == 1 && (col == 5))
        //    {
        //        cell.IsSelected = true;
        //    }

        //    col += 1;

        //    if (ColumnCount <= col)
        //    {
        //        col = 0;
        //        row += 1;
        //    }
        //}
        ////var coldSize = new Size(ColumnCount * 10, RowCount * 10);
        ////return new Size(Math.Max(coldSize.Width, size.Width), Math.Max(coldSize.Height, size.Height));
        //return new Size(ColumnCount * (10 + magin), RowCount * (10 + magin));
        return base.ArrangeOverride(finalSize);
    }


    public override void Render(DrawingContext dc)
    {
        var margin = 4;
        dc.FillRectangle(new SolidColorBrush(Color.FromUInt32(0xFF9EAD86)), Bounds);
        var dx = Bounds.X;
        var dy = Bounds.Y;
        List<Position> result = [.. _tempPositions, .. this._positions];
        var selectedBrush = new ImmutableSolidColorBrush(Color.FromUInt32(0xFF000000));
        var unselectedBrush = new ImmutableSolidColorBrush(Color.FromUInt32(0xFFC2C3C9));
        foreach (var row in Enumerable.Range(0, RowCount)) // dx
        {
            foreach (var col in Enumerable.Range(0, ColumnCount)) // dy
            {
                var pos = new Position(row, col);
                var isSelected = result.Contains(pos);

                var brush = isSelected switch
                {
                    true => selectedBrush,
                    _ => unselectedBrush,
                };

                var offset = new Point(col * (side + margin) + dx, row * (side + margin) + dy);

                dc.DrawRectangle(Brushes.Transparent, new Pen(brush), new Rect(offset, new Size(side, side)));

                dc.FillRectangle(brush, new Rect(new Point(offset.X + margin, offset.Y + margin), new Size(side - margin * 2, side - margin * 2)));
            }
        }
    }


    private void EliminateBlock()
    {
        var scope = 0;
        var maxRowIndex = 0;
        foreach (var r in Enumerable.Range(0, RowCount).Reverse())
        {
            var flag = true;
            foreach (var c in Enumerable.Range(0, ColumnCount))
            {
                var p = new Position(r, c);
                if (!Positions.Contains(p))
                {
                    flag = false;
                    break;
                }
            }

            if (flag)
            {
                _positions.RemoveAll(_positions.Where(v => v.Row == r));
                scope += 10;
                maxRowIndex = Math.Max(maxRowIndex, r);
            }
        }

        if (maxRowIndex > 0)
        {

            foreach (var i in Enumerable.Range(0, _positions.Count))
            {
                var ps = _positions[i];
                if (ps.Row <= maxRowIndex)
                {
                    _positions.RemoveAt(i);
                    _positions.Insert(i, new Position(ps.Row + (scope / 10), ps.Column));
                }
            }
            Scope += scope;
        }

    }

}
