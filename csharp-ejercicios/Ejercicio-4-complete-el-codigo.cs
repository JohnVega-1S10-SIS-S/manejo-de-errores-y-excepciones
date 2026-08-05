try
{
    int numero = int.Parse("ABC");
}
catch (FormatException)
{
    Console.WriteLine("El dato ingresado no es un número.");
}
finally
{
    Console.WriteLine("Programa finalizado.");
}