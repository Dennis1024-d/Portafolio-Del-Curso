using System;

class Program
{
    static void Llenar(int[,] m)
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write($"Ingrese [{i},{j}]: ");
                m[i, j] = int.Parse(Console.ReadLine());
            }
        }
    }

   
    static bool Simetrica(int[,] m)
    {
        for (int i = 0; i < 3; i++)
        {
            if (m[i, 0] != m[i, 2]) 
            {
                return false;
            }
        }
        return true;
    }

    static void Main()
    {
        int[,] matriz = new int[3, 3];

        Llenar(matriz);


        if (Simetrica(matriz))
            Console.WriteLine("La matriz ES simétrica respecto al eje Y");
        else
            Console.WriteLine("La matriz NO es simétrica respecto al eje Y");

    }
}