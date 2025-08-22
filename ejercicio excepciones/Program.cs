using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        int cantidadNotas = 0;
        double suma = 0;

        while (true)
        {
            try
            {
                Console.Write("¿Cuántas notas va a ingresar? ");
                string? entrada = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(entrada))
                    throw new FormatException();

                cantidadNotas = int.Parse(entrada);

                if (cantidadNotas <= 0)
                    throw new Exception("El número de notas debe ser mayor que cero.");

                break; 
            }
            catch (FormatException)
            {
                Console.WriteLine("Entrada inválida. Escriba un número entero mayor que cero (ej: 3). Intente de nuevo.\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex.Message} Intente de nuevo.\n");
            }
        }

        for (int i = 1; i <= cantidadNotas; i++)
        {
            while (true)
            {
                try
                {
                    Console.Write($"Ingrese la nota #{i} (0 a 100): ");
                    string? entradaNota = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(entradaNota))
                        throw new FormatException();

                    entradaNota = entradaNota.Replace(',', '.');

                    double nota = double.Parse(entradaNota, CultureInfo.InvariantCulture);

                    if (nota < 0 || nota > 100)
                        throw new Exception("La nota debe estar entre 0 y 100.");

                    suma += nota;
                    break; 
                }
                catch (FormatException)
                {
                    Console.WriteLine("La nota debe ser numérica (ej: 75 o 89.5). Intente de nuevo.\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"{ex.Message} Intente de nuevo.\n");
                }
            }
        }

        try
        {
            double promedio = suma / cantidadNotas; 
            Console.WriteLine($"\nPromedio de {cantidadNotas} notas: {promedio:F2}");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("No se puede dividir entre cero. Reinicie e ingrese al menos 1 nota.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error inesperado al calcular el promedio: {ex.Message}");
        }

        Console.WriteLine("\nPresione cualquier tecla para salir...");
        Console.ReadKey();
    }
}
