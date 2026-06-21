using Mindbox.Geometry.Shapes;

namespace Mindbox.Geometry.Tests;

internal class TriangleTests
{
    [Test]
    public void Create_CorrectSides_ValidTriangle()
    {
        // Arrange

        var sideA = 3.0;
        var sideB = 4.0;
        var sideC = 5.0;


        // Act

        var triangle = new Triangle(sideA, sideB, sideC);


        // Assert

        Assert.That(triangle, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(triangle.SideA, Is.EqualTo(sideA));
            Assert.That(triangle.SideB, Is.EqualTo(sideB));
            Assert.That(triangle.SideC, Is.EqualTo(sideC));
        });
    }

    [TestCase(-1, 3, 4)]
    [TestCase(3, -1, 4)]
    [TestCase(3, 4, -1)]
    [TestCase(1, 2, 10)]
    public void Create_InvalidSides_ThrowsException(double sideA, double sideB, double sideC)
    {
        Assert.Throws<ArgumentException>(() => new Triangle(sideA, sideB, sideC));
    }

    [TestCase(3, 4, 5)]
    [TestCase(4, 5, 6)]
    public void CalculateArea_ReturnsArea(double sideA, double sideB, double sideC)
    {
        // Arrange

        var expectedArea = CalculateExpectingArea(sideA, sideB, sideC);
        var triangle = new Triangle(sideA, sideB, sideC);


        // Act

        var result = triangle.CalculateArea();


        // Assert

        Assert.That(result, Is.EqualTo(expectedArea).Within(1e-9));
    }

    private static double CalculateExpectingArea(double sideA, double sideB, double sideC)
    {
        var semiperimeter = (sideA + sideB + sideC) / 2;
        return Math.Sqrt(
            semiperimeter *
            (semiperimeter - sideA) *
            (semiperimeter - sideB) *
            (semiperimeter - sideC));
    }
}
