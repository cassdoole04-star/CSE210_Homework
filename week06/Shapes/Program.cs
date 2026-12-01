using System;

class Program
{
    static void Main(string[] args)
    {
        List<Shape> shapes = new List<Shape>();

        shapes.Add(new Circle("Red", 5));
        shapes.Add(new Square("Blue", 4));
        shapes.Add(new Rectangle("Green", 3, 6));

        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"Shape: {shape.GetType().Name}, Color: {shape.Color}, Area: {shape.Area()}");
        }

        foreach (Shape shape in shapes)
        {
            if (shape is Circle circle)
            {
                Console.WriteLine($"Circle Circumference: {circle.GetCircumference()}");
            }
        }
    }
}