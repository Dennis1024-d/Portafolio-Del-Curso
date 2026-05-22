using System;

class Program
{
    static void Notas(int[] notas)
    {
        Random rnd = new Random();

        for (int i = 0; i < 10; i++)
        {
            notas[i] = rnd.Next(50, 101);
        }
    }

    static void Reporte(int[] notas)
    {
        for (int i = 0; i < 10; i++)
        {
            if (notas[i] >= 50 && notas[i] <= 64)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
            }
            else if (notas[i] >= 65 && notas[i] <= 79)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }

            Console.Write(notas[i] + " ");
        }

        Console.ResetColor();
        Console.WriteLine();
    }

    static void Estadisticas(int[] notas)
    {
        int suma = 0;
        int calificacionMayor = notas[0];
        int calificacionMenor = notas[0];

        for (int i = 0; i < 10; i++)
        {
            suma += notas[i];

            if (notas[i] > calificacionMayor)
            {
                calificacionMayor = notas[i];
            }

            if (notas[i] < calificacionMenor)
            {
                calificacionMenor = notas[i];
            }
        }

        double promedio = (double)suma / 10;

        Console.WriteLine("Promedio: " + promedio);
        Console.WriteLine("Mayor: " + calificacionMayor);
        Console.WriteLine("Menor: " + calificacionMenor);
    }

    static void Main()
    {
        int[] notas = new int[10];

        Notas(notas);

        int menu;

        do
        {
            Console.Clear();
            Console.WriteLine("Calificación de un curso");
            Console.WriteLine("1. Reporte de rendimiento");
            Console.WriteLine("2. Estadisticas");
            Console.WriteLine("3. Salir");

            menu = int.Parse(Console.ReadLine());

            switch (menu)
            {
                case 1:
                    Console.Clear();
                    Console.WriteLine("Reporte de rendimiento:");
                    Reporte(notas);
                    Console.ReadKey();
                    break;

                case 2:
                    Console.Clear();
                    Console.WriteLine("Estadisticas:");
                    Estadisticas(notas);
                    Console.ReadKey();
                    break;

                case 3:
                    Console.WriteLine("Salio del programa");
                    break;
            }

        } while (menu != 3);
    }
}