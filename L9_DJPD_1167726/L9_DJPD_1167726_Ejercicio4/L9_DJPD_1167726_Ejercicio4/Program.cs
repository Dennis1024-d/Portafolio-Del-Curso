using System;
class Program
{
    static void Main(string[] args)
    {
        int PuntosSalud = 10;

        recibirDaño(ref  PuntosSalud);
        mostrarSalud(PuntosSalud);

        curar(ref PuntosSalud);
        mostrarSalud(PuntosSalud);

        calificar(PuntosSalud);   
    }
    static void recibirDaño(ref int PuntosSalud)
    {
        PuntosSalud -= 5;

        if (PuntosSalud < 0)
            PuntosSalud = 0;
    }

    static void curar(ref int PuntosSalud) 
    {
        PuntosSalud += 3;

        if (PuntosSalud > 15)
            PuntosSalud = 15;
    }

    static void mostrarSalud(int puntosSalud)
    {
        if (puntosSalud >= 11 && puntosSalud <= 15)
            Console.ForegroundColor = ConsoleColor.Green;
        else if (puntosSalud >= 6 && puntosSalud <= 10)
            Console.ForegroundColor = ConsoleColor.Yellow;
        else
            Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Salud actual: " + puntosSalud);
        Console.ResetColor();
    }

    static void calificar(int puntosSalud)
    {
        string califiacion;

        if (puntosSalud == 15)
            califiacion = "S";
        else if (puntosSalud >= 11)
            califiacion = "B";
        else 
            califiacion = "C";
       
        Console.WriteLine("Calificación: " + califiacion);
    }
}