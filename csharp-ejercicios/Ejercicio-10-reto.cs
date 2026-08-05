using System;

class Program
{
    static void Main()
    {
        bool salir = false;

        while (!salir)
        {
            Console.WriteLine("\n===== CALCULADORA =====");
            Console.WriteLine("1. Sumar");
            Console.WriteLine("2. Restar");
            Console.WriteLine("3. Multiplicar");
            Console.WriteLine("4. Dividir");
            Console.WriteLine("5. Salir");

            Console.Write("Seleccione una opción: ");

            try
            {
                int opcion = int.Parse(Console.ReadLine());

                if (opcion == 5)
                {
                    salir = true;
                    continue;
                }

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
                Console.WriteLine("Debe ingresar únicamente números.");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("No es posible dividir entre cero.");
            }
            finally
            {
                Console.WriteLine("Operación finalizada.");
            }
        }

        Console.WriteLine("Programa terminado.");
    }
}