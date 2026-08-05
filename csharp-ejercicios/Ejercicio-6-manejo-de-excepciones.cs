Console.Write("Edad: ");

try
{
    int edad = int.Parse(Console.ReadLine());

    if (edad < 0)
    {
        Console.WriteLine("La edad no puede ser negativa.");
    }
    else
    {
        Console.WriteLine($"Su edad es {edad}");
    }
}
catch (FormatException)
{
    Console.WriteLine("Debe ingresar un número válido.");
}