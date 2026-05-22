using System;

class Program
{


    static bool PalabraPalindromo(char[] palabras)
    {
    for (int i = 0; i < palabras.Length / 2; i++)
    {
        if (palabras[i] != palabras[palabras.Length - 1 - i])
        {
            return false;
        }
    }
    return true;
}

    static void Main()
    {

    Console.WriteLine("Ingrese una palabra");
    string texto = Console.ReadLine().ToLower();

    char[] palabras = new char[texto.Length];

    for (int i = 0; i < texto.Length; i++)
    {
        palabras[i] = texto[i];
    }

    Console.WriteLine(PalabraPalindromo(palabras));
}
}