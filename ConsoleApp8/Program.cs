
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RunMenu();
        }

        static void RunMenu()
        {
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("Menú de operaciones");
                Console.WriteLine("1) Calcular el n-ésimo número de Fibonacci (recursivo)");
                Console.WriteLine("2) Mostrar los primeros n números de la serie Fibonacci (recursivo)");
                Console.WriteLine("3) Salir");
                Console.Write("Elige una opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        int n = LeerEnteroPositivo("Introduce el valor de n (entero positivo): ");
                        if (n > 45)
                        {
                            Console.WriteLine("Aviso: la implementación recursiva crece exponencialmente y puede tardar mucho para valores grandes.");
                        }
                        try
                        {
                            long resultado = fibonnaci(n);
                            Console.WriteLine($"F({n}) = {resultado}");
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        Pausa();
                        break;

                    case "2":
                        int m = LeerEnteroPositivo("Introduce cuántos elementos mostrar (entero positivo): ");
                        if (m > 45)
                        {
                            Console.WriteLine("Aviso: mostrar muchos elementos con la implementación recursiva puede tardar.");
                        }
                        for (int i = 1; i <= m; i++)
                        {
                            try
                            {
                                long fi = fibonnaci(i);
                                Console.WriteLine($"F({i}) = {fi}");
                            }
                            catch (ArgumentException ex)
                            {
                                Console.WriteLine(ex.Message);
                                break;
                            }
                        }
                        Pausa();
                        break;

                    case "3":
                        salir = true;
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Pulsa una tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static int LeerEnteroPositivo(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string line = Console.ReadLine();
                if (int.TryParse(line, out int value) && value > 0)
                    return value;
                Console.WriteLine("Por favor introduce un entero positivo válido.");
            }
        }

        static void Pausa()
        {
            Console.WriteLine("Pulsa cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // Función recursiva solicitada: `fibonnaci`
        // Definición usada: F(1)=1, F(2)=1, F(n)=F(n-1)+F(n-2)
        static long fibonnaci(int n)
        {
            if (n <= 0)
                throw new ArgumentException("El parámetro debe ser un entero positivo.", nameof(n));

            // Casos base para detener la recursión
            if (n == 1 || n == 2)
                return 1;

            // Llamadas recursivas
            return fibonnaci(n - 1) + fibonnaci(n - 2);
        }
    }
}
