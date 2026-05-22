using System;

class Program
{

    static string ConvertirTemperatura(string celsiusTexto, ref double fahrenheit)
    {

        double celsius = double.Parse(celsiusTexto);

   
        fahrenheit = (celsius * 9 / 5) + 32;


        string resultado = "Temperatura en Fahrenheit: " + fahrenheit;

        return resultado;
    }


    static void Main(string[] args)
    {
        string celsiusTexto;
        double f = 0;
        string mensaje;

        Console.Write("Ingrese temperatura en Celsius: ");
        celsiusTexto = Console.ReadLine();

        mensaje = ConvertirTemperatura(celsiusTexto, ref f);

        Console.WriteLine(mensaje);
    }
}