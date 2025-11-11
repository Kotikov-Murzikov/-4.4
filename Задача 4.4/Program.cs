
Console.Write("Введите координату x: ");
double x = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите координату y: ");
double y = Convert.ToDouble(Console.ReadLine());

if (x > 4)
{
    Console.WriteLine($"Точка во второй области.");
}
else
{
    Console.WriteLine($"Точка в первой области.");
}