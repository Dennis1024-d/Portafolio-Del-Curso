class Program
{
    static int pares(int[,] matriz)
    {
        int contador = 0;
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 6; j++)
            {
                if (matriz[i, j] % 2 == 0)
                {
                    contador++;
                }
            }
        }
        return contador;
    }




    static int impares(int[,] matriz)
    {
        int contador = 0;

        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 6; j++)
            {
                if (matriz[i, j] % 2 != 0)
                {
                    contador++;
                }
            }
        }

        return contador;
    }

    static void Llenar(int[,] matriz)
    {
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 6; j++)
            {
                Console.Write($"Ingrese [{i},{j}]: ");
                m[i, j] = int.Parse(Console.ReadLine());
            }
        }
    }

    static void Main(string[] args)
    {
        int[,] matriz = new int[4, 6];

        Llenar(matriz);

        int par = pares (matriz);
        int impar = impares(matriz);

        Console.WriteLine("La cantidad de pares es: " + par);
        Console.WriteLine("La cantidad de impares es: " + impar);

    }
}