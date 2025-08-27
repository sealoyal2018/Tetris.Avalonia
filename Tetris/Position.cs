namespace Tetris;

public record Position
{
    public int Row { get; private set; }
    public int Column { get; private set; }

    public Position(int row, int column)
    {
        Row = row; 
        Column = column;
    }

    public Position WithRow(int Row)
    {
        return new Position(Row, this.Column);
    }

    public Position WithColumn(int Column)
    {
        return new Position(this.Row, Column);
    }

    public void SetRow (int Row)
    {
        this.Row = Row;
    }
    public void SetColumn(int column)
    {
        this.Column = column;
    }

    //public static bool operator ==(Position left, Position right)
    //{
    //    return left.Row == right.Row && left.Column == right.Column;
    //}

    //public static bool operator!=(Position left, Position right)
    //{
    //    return left != right;
    //}


}
