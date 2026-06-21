namespace Mindbox.Geometry.Shapes;

public class Circle : IShape
{
    private const double PI = Math.PI;

    public Circle(double radius)
    {
        if (radius <= 0)
            throw new ArgumentException("Circle radius cannot be less than or equal to zero");

        Radius = radius;
    }

    public double Radius { get; }

    public double CalculateArea()
        => PI * Radius * Radius;
}
