public class Rectangle : Shape
{
    private double _length;
    private double _width;

    public Rectangle(string color, double width, double height) : base(color)
    {
        _width = width;
        _length = height;
    }

    public override double Area()
    {
        return _width * _length;
    }
}