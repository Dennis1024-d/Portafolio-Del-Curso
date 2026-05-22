
class Program
{
    static int DiagonalPrincipal(int[,] matriz)
    {
        int suma = matriz[0, 0] + matriz[1, 1] + matriz[2, 2] + matriz[3, 3] + matriz[4, 4];

        return (suma);
    }

    static int DiagonalSecundaria(int[,] matriz)
    {
        return matriz[4, 0] + matriz[3, 1] + matriz[2, 2] + matriz[1, 3] + matriz[0, 4];
    }

    static void Llenar(int[,] m)
    {
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                Console.Write($"Ingrese [{i},{j}]: ");
                m[i, j] = int.Parse(Console.ReadLine());
            }
        }
    }

    static void Main(string[] args)
    {
        int[,] matriz = new int[5, 5];

        Llenar(matriz);

        int suma1 = DiagonalPrincipal(matriz);
        int suma2 = DiagonalSecundaria(matriz);

        Console.WriteLine("Suma diagonal principal: " + suma1);
        Console.WriteLine("Suma diagonal secundaria: " + suma1);

    }
}