using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("===== CALCULADORA =====");
        Console.WriteLine("1. Sumar");
        Console.WriteLine("2. Restar");
        Console.WriteLine("3. Multiplicar");
        Console.WriteLine("4. Dividir");
        Console.Write("Seleccione una opción: ");

        try
        {
            int opcion = int.Parse(Console.ReadLine());

            Console.Write("Ingrese el primer número: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Ingrese el segundo número: ");
            double b = double.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.WriteLine($"Resultado: {a + b}");
                    break;

                case 2:
                    Console.WriteLine($"Resultado: {a - b}");
                    break;

                case 3:
                    Console.WriteLine($"Resultado: {a * b}");
                    break;

                case 4:
                    if (b == 0)
                        throw new DivideByZeroException();

                    Console.WriteLine($"Resultado: {a / b}");
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("La entrada no es válida.");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("No se puede dividir entre cero.");
        }
        finally
        {
            Console.WriteLine("Fin del programa.");
        }
    }
}