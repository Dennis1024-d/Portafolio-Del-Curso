
class Program
{

    static void Notas(float[,] matriz)
    {
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"\nEstudiante {i + 1}:");

            for (int j = 0; j < 4; j++)
            {
                Console.Write($"Nota {j + 1}: ");
                matriz[i, j] = float.Parse(Console.ReadLine());
            }
        }
    }

    static float Promedio(float[,] matriz, int estudiante)
    {
        float suma = 0;

        for (int j = 0; j < 4; j++)
        {
            suma += matriz[estudiante, j];
        }

        return suma / 4;
    }


    static bool Aprueba(float promedio)
    {
        return promedio >= 61;
    }

    static void Main()
    {
        float[,] notas = new float[5, 4];

        Notas(notas);

        Console.WriteLine("\nResultados:");

        for (int i = 0; i < 5; i++)
        {
            float prom = Promedio(notas, i);
            bool estado = Aprueba(prom);

            Console.Write("Estudiante " + (i + 1));
            Console.Write("Promedio: " + prom);

            if (estado)
                Console.WriteLine("Aprobado");
            else
                Console.WriteLine("Reprobado");
        }

    }
}