Console.Write("Ingrese el primer número: ");

try
{
    int a = int.Parse(Console.ReadLine());
    Console.Write("Ingrese el segundo número: ");
    int b = int.Parse(Console.ReadLine());
    Console.WriteLine($"Resultado = {a / b}");
}
catch (Exception)
{
    Console.WriteLine("Ha ocurrido un error.");
}
finally
{
    Console.WriteLine("Fin del programa.");
}