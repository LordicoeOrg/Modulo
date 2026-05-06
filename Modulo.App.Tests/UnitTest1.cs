using Modulo.App;

namespace Modulo.App.Tests;

public class UnitTest1
{
    [Fact]
    public void ProductOfRemainders_ReturnsExpectedValue()
    {
        var calculator = new ModuloCalculator();

        var result = calculator.ProductOfRemainders((10, 3), (14, 4), (25, 6));

        Assert.Equal(2, result);
    }

    [Fact]
    public void Modulo_Throws_WhenDivisorIsZero()
    {
        var calculator = new ModuloCalculator();

        Assert.Throws<DivideByZeroException>(() => calculator.Modulo(10, 0));
    }
}
