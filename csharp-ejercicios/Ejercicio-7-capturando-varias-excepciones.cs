try
{
    Console.Write("Ingrese un número: ");
    int a = int.Parse(Console.ReadLine());

    Console.Write("Ingrese otro número: ");
    int b = int.Parse(Console.ReadLine());

    Console.WriteLine($"Resultado: {a / b}");
}
catch (FormatException)
{
    Console.WriteLine("Debe ingresar únicamente números.");
}
catch (DivideByZeroException)
{
    Console.WriteLine("No es posible dividir entre cero.");
}