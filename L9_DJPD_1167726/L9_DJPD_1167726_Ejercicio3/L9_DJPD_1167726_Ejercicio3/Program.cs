using System;
class Program
{
    static void Main(string[] args)
    {
        double precio = 48.50;
        double descuento = 0.15;

        Console.WriteLine("Precio original: " + precio);

        Descuento(descuento, ref precio);

        Console.WriteLine("Precio con descuento 15% de descuento: ." + precio);
    }

    static void Descuento(double porcentaje, ref double precio)
    {
        double rebaja = precio * porcentaje;
        precio = precio - rebaja;
    }
        
}