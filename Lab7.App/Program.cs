
using Lab7.Core;

Calculator calculator = new Calculator();

Console.WriteLine("Калькулятор");
Console.WriteLine("10 + 5 = " + calculator.Add(10, 5));
Console.WriteLine("10 - 5 = " + calculator.Subtract(10, 5));
Console.WriteLine("10 * 5 = " + calculator.Multiply(10, 5));
Console.WriteLine("10 / 5 = " + calculator.Divide(10, 5));
