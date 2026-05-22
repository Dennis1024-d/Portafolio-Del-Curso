int n = 1;

for (int numero1 = 1; numero1 <= 12; numero1++)
{
    Console.WriteLine("Tabla del " + n++);

    for (int numero2 = 1; numero2 <= 10; numero2++)
    {
        int resultado = numero1 * numero2;
        Console.WriteLine(numero1 + " x " + numero2 + " = " + resultado);
    }

    Console.WriteLine();
}

Console.ReadLine();