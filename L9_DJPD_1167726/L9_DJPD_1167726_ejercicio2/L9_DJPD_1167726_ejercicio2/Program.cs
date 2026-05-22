using System;
class Program
{
    static void Main(string[] args)
    {
        int A = 4;
        int B = 13;

        Console.WriteLine("Antes del intercambio:");
        Console.WriteLine("A = " + A);
        Console.WriteLine("B = " + B);

        Intercambio(ref A, ref B);

        Console.WriteLine("Después del intercambio:");
        Console.WriteLine("A = " + A);
        Console.WriteLine("B = " + B);
    }

    static void Intercambio(ref int a, ref int b)
    {
        int temp = a;
        a = b;
        b = temp;
    }
}