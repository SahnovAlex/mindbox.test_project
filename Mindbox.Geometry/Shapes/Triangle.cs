namespace Mindbox.Geometry.Shapes;

public class Triangle : IShape
{
    private double _sideA;
    private double _sideB;
    private double _sideC;

    public Triangle(double sideA, double sideB, double sideC)
    {
        if (!IsValid(sideA, sideB, sideC))
            throw new ArgumentException("Incorrect triangle side values");

        SideA = sideA;
        SideB = sideB;
        SideC = sideC;
    }

    public double SideA
    {
        get => _sideA;
        private set
        {
            if (value <= 0)
                throw ShapeSideException();

            _sideA = value;
        }
    }

    public double SideB
    {
        get => _sideB;
        private set
        {
            if (value <= 0)
                throw ShapeSideException();

            _sideB = value;
        }
    }

    public double SideC
    {
        get => _sideC;
        private set
        {
            if (value <= 0)
                throw ShapeSideException();

            _sideC = value;
        }
    }

    public double CalculateArea()
    {
        if (IsRightTriangle())
            return MultiplyLegs() / 2;

        var semiperimeter = (SideA + SideB + SideC) / 2;

        var squareOfArea =
            semiperimeter *
            (semiperimeter - SideA) *
            (semiperimeter - SideB) *
            (semiperimeter - SideC);

        return Math.Sqrt(squareOfArea);
    }

    private double MultiplyLegs()
    {
        var max = GetMaxSide();

        if (max == SideA)
            return SideB * SideC;

        if (max == SideB)
            return SideC * SideA;

        return SideA * SideB;
    }

    

    private double GetMaxSide()
    {
        return Math.Max(SideA, Math.Max(SideB, SideC));
    }

    private bool IsRightTriangle()
    {
        var max = GetMaxSide();

        if (max == SideA)
            return Math.Abs(SideB * SideB + SideC * SideC - SideA * SideA) < 1e-9;

        if (max == SideB)
            return Math.Abs(SideA * SideA + SideC * SideC - SideB * SideB) < 1e-9;

        return Math.Abs(SideA * SideA + SideB * SideB - SideC * SideC) < 1e-9;
    }

    private static bool IsValid(double sideA, double sideB, double sideC)
    {
        return
            sideA + sideB > sideC &&
            sideA + sideC > sideB &&
            sideB + sideC > sideA;
    }

    private static ArgumentException ShapeSideException()
        => new("Triangle side cannot be less than or equal to zero");
}
