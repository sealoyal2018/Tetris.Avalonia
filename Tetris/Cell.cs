using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace Tetris;
internal class Cell : Control
{
    private const double side = 20;


    public static readonly StyledProperty<bool> IsSelectedProperty =
        AvaloniaProperty.Register<Cell, bool>(nameof(IsSelected), defaultValue: false);
    public bool IsSelected
    { get => GetValue(IsSelectedProperty); set => SetValue(IsSelectedProperty, value); }

    public static readonly StyledProperty<int> RowProperty =
        AvaloniaProperty.Register<Cell, int>(nameof(Row), defaultValue: 0);
    public int Row { get => GetValue(RowProperty); set => SetValue(RowProperty, value); }

    public static readonly StyledProperty<int> ColumnProperty =
        AvaloniaProperty.Register<Cell, int>(nameof(Column), defaultValue: 0);
    public int Column { get => GetValue(ColumnProperty); set => SetValue(ColumnProperty, value); }

    public Cell()
    {
        AffectsRender<Cell>(Cell.IsSelectedProperty);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        return new Size(side, side);
    }

    private int margin = 3;
    public override void Render(DrawingContext dc)
    {
        var brush = IsSelected switch
        {
            true => new ImmutableSolidColorBrush(Color.FromUInt32(0xFF000000)),
            _ => new ImmutableSolidColorBrush(Color.FromUInt32(0xFFC2C3C9)),
        };
        dc.FillRectangle(brush, new Rect(new Point(margin, margin), new Size(side - margin*2, side - margin*2)));
        dc.DrawRectangle(Brushes.Transparent, new Pen(brush), new Rect(new Point(0, 0), new Size(side , side)));
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        return base.ArrangeOverride(finalSize);
    }
}
