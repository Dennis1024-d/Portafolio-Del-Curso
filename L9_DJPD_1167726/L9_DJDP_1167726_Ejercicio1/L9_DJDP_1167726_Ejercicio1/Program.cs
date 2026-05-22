using System;
class program
{
    static void Main(string[] args)
    {
        Console.Write("Ingrese una palabra: ");
        string texto = Console.ReadLine();

        Contar(texto);
}

static void Contar(string cadena)
{
    int Cantidad = cadena.Length;
        Console.WriteLine("La cantidad de caracteres que contiene la palabra es: " + Cantidad);
}
}

