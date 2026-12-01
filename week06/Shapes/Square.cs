public class Square : Shape
{
    private double _sideLength;

    public Square(string color, double sideLength) : base(color)
    {
        _sideLength = sideLength;
    }

    public double SideLength
    {
        get { return _sideLength; }
        set { _sideLength = value; }
    }

    public override double Area()
    {
        return _sideLength * _sideLength;
    }
}