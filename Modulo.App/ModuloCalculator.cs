namespace Modulo.App;

public class ModuloCalculator
{
    public int Modulo(int dividend, int divisor)
    {
        if (divisor == 0)
        {
            throw new DivideByZeroException("Divisor cannot be zero.");
        }

        return dividend % divisor;
    }

    public int Multiply(params int[] numbers)
    {
        ArgumentNullException.ThrowIfNull(numbers);

        var product = 1;

        foreach (var number in numbers)
        {
            product *= number;
        }

        return product;
    }

    public int ProductOfRemainders(params (int dividend, int divisor)[] pairs)
    {
        ArgumentNullException.ThrowIfNull(pairs);

        var remainders = pairs
            .Select(pair => Modulo(pair.dividend, pair.divisor))
            .ToArray();

        return Multiply(remainders);
    }
}
