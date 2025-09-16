using System;

class Calculator
{
    private double currentValue = 0;
    private double memoryValue = 0;

    public void Run()
    {
        while (true)
        {
            Console.WriteLine($"Текущее значение: {currentValue}");
            Console.Write("Введите команду или число: ");
            string input = Console.ReadLine().Trim().ToLower();

            if (input == "exit") break;

            if (double.TryParse(input, out double number))
            {
                currentValue = number;
                continue;
            }

            switch (input)
            {
                case "+":
                    currentValue = Add(currentValue, ReadNumber());
                    break;
                case "-":
                    currentValue = Subtract(currentValue, ReadNumber());
                    break;
                case "*":
                    currentValue = Multiply(currentValue, ReadNumber());
                    break;
                case "/":
                    double divisor = ReadNumber();
                    if (divisor == 0)
                    {
                        Console.WriteLine("Ошибка: деление на ноль!");
                        currentValue = 0;
                    }
                    else
                        currentValue = Divide(currentValue, divisor);
                    break;
                case "%":
                    currentValue = Remainder(currentValue, ReadNumber());
                    break;
                case "rec":
                    if (currentValue == 0)
                    {
                        Console.WriteLine("Ошибка: деление на ноль!");
                        currentValue = 0;
                    }
                    else
                        currentValue = Reciprocal(currentValue);
                    break;
                case "sqr":
                    currentValue = Square(currentValue);
                    break;
                case "sqrt":
                    if (currentValue < 0)
                    {
                        Console.WriteLine("Ошибка: извлечение корня из отрицательного числа!");
                        currentValue = 0;
                    }
                    else
                        currentValue = Math.Sqrt(currentValue);
                    break;
                case "mplus":
                    memoryValue += currentValue;
                    break;
                case "mminus":
                    memoryValue -= currentValue;
                    break;
                case "mr":
                    currentValue = memoryValue;
                    break;
                case "clear":
                    currentValue = 0;
                    break;
                default:
                    Console.WriteLine("Неизвестная команда!");
                    break;
            }
        }
    }

    private double ReadNumber()
    {
        while (true)
        {
            Console.Write("Введите число: ");
            string input = Console.ReadLine();
            if (double.TryParse(input, out double number))
                return number;
            Console.WriteLine("Ошибка: введите корректное число!");
        }
    }

    private double Add(double a, double b) => a + b;
    private double Subtract(double a, double b) => a - b;
    private double Multiply(double a, double b) => a * b;
    private double Divide(double a, double b) => a / b;
    private double Remainder(double a, double b) => a % b;
    private double Reciprocal(double a) => 1 / a;
    private double Square(double a) => a * a;
}

class Program
{
    static void Main(string[] args)
    {
        Calculator calculator = new Calculator();
        calculator.Run();
    }
}
