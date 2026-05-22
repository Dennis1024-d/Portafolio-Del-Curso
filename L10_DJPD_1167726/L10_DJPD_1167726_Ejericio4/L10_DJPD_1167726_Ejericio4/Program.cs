using System;

class Program
{
    // 4.1 agregarPuntos (por referencia)
    static int Puntos(ref int puntos)
    {
        puntos += 10;

        if (puntos > 100)
        {
            puntos = 100;
        }

        return puntos;
    }

    // 4.2 quitarPuntos (por referencia)
    static int quitar(ref int puntos)
    {
        puntos -= 7;

        if (puntos < 0)
        {
            puntos = 0;
        }

        return puntos;
    }

    // 4.3 obtenerNivel (por valor)
    static string obtenerNivel(int puntos)
    {
        if (puntos >= 80 && puntos <= 100)
        {
            return "Avanzado";
        }
        else if (puntos >= 50 && puntos <= 79)
        {
            return "Intermedio";
        }
        else
        {
            return "Básico";
        }
    }

    static string evaluar(int puntos)
    {
        if (puntos == 100)
        {
            return "Excelente";
        }
        else if (puntos >= 70 && puntos <= 99)
        {
            return "Aprobado";
        }
        else
        {
            return "Reprobado";
        }
    }

    static void Main(string[] args)
    {
        int puntos;

        Console.Write("Ingrese puntos iniciales: ");
        puntos = int.Parse(Console.ReadLine());

        Console.WriteLine("Puntos iniciales: " + puntos);

        Console.WriteLine("Después de agregar: " + Puntos(ref puntos));
        Console.WriteLine("Después de quitar: " + quitar(ref puntos));

        Console.WriteLine("Nivel: " + obtenerNivel(puntos));
        Console.WriteLine("Estado: " + evaluar(puntos));
    }
}