public class Shape
{
    private string _color;

    public Shape(string color)
    {
        _color = color;
    }

    public string Color
    {
        get { return _color; }
    }

    public void setColor(string color)
    {
        _color = color;
    }

    public virtual double Area()
    {
        return 0;
    }
}