using Mindbox.Geometry.Shapes;

namespace Mindbox.Geometry.Tests;

internal class CircleTests
{
    [Test]
    public void Create_RadiusGreaterThanZero_ValidCircle()
    {
        // Arrange

        var radius = 3.0;


        // Act

        var circle = new Circle(radius);


        // Assert

        Assert.That(circle, Is.Not.Null);
        Assert.That(circle.Radius, Is.EqualTo(radius));
    }

    [Test]
    public void Create_RadiusLessThanZero_ThrowsException()
    {
        // Arrange

        var zeroValue = 0;
        var negativeValue = -1;


        // Act
        // Assert

        Assert.Throws<ArgumentException>(() => new Circle(zeroValue));
        Assert.Throws<ArgumentException>(() => new Circle(negativeValue));
    }

    [Test]
    public void CalculateArea_ReturnsCorrectValue()
    {
        // Arrange

        var expectedArea = Math.PI * 9;
        var circle = new Circle(3);


        // Act

        var result = circle.CalculateArea();


        // Assert

        Assert.That(result, Is.EqualTo(expectedArea).Within(1e-9));
    }
}
