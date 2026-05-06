using Modulo.App;

var calculator = new ModuloCalculator();

var remainders = new[]
{
    calculator.Modulo(10, 3),
    calculator.Modulo(14, 4),
    calculator.Modulo(25, 6)
};

var product = calculator.Multiply(remainders);

Console.WriteLine($"Remainders: {string.Join(", ", remainders)}");
Console.WriteLine($"Product of remainders: {product}");
