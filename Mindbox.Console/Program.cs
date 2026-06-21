namespace Mindbox.Console;

using Mindbox.Geometry;
using Mindbox.Geometry.Shapes;
using System;

public class Program
{
    public static async Task Main()
    {
        var circle1 = new Circle(3);

        var triangle1 = new Triangle(3, 4, 5);
        var triangle2 = new Triangle(4, 5, 6);
        var triangle3 = new Triangle(5, 6, 7);
        var triangle4 = new Triangle(6, 7, 8);

        Console.WriteLine($"circle1 area: {circle1.CalculateArea()}");
        Console.WriteLine($"triangle1 area: {triangle1.CalculateArea()}");
        Console.WriteLine($"triangle2 area: {triangle2.CalculateArea()}");
        Console.WriteLine($"triangle3 area: {triangle3.CalculateArea()}");
        Console.WriteLine($"triangle4 area: {triangle4.CalculateArea()}");

        var shapes = new List<IShape>()
        {
            circle1,
            triangle1,
            triangle2,
            triangle3,
            triangle4
        };

        foreach (var shape in shapes)
        {
            Console.WriteLine($"Unknown shape area: {shape.CalculateArea()}");
        }

        Console.ReadKey();
    }
}