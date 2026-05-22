using System;

class Program
{
    
    static int Sumar(int numero)
    {
        int suma = 0;

        while (numero > 0)
        {
            suma += numero % 10;  
            numero = numero / 10; 
        }

        return suma;
    }

    static void Main(string[] args)
    {
        Console.Write("Ingrese un número entero positivo: ");
        int num = int.Parse(Console.ReadLine());

        int resultado = Sumar(num);

        Console.WriteLine("La suma es de: " + resultado);
    }
}

