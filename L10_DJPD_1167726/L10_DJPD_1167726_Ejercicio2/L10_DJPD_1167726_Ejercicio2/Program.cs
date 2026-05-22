using System;

class Program
{
    // FUNCIÓN (manipulación)
    static string GenerarCorreo(string nombre1, string nombre2, string apellidoP, string apellidoM)
    {
        string correo;

        correo = nombre1.Substring(0, 1) + nombre2.Substring(0, 1) + apellidoP + apellidoM.Substring(0, 1) + "@correo.url.edu.gt";

        return correo;
    }

    static void Main(string[] args)
    {
        string n1, n2, ap, am, correo;

        Console.Write("Primer nombre: ");
        n1 = Console.ReadLine();

        Console.Write("Segundo nombre: ");
        n2 = Console.ReadLine();

        Console.Write("Apellido paterno: ");
        ap = Console.ReadLine();

        Console.Write("Apellido materno: ");
        am = Console.ReadLine();

        correo = GenerarCorreo(n1, n2, ap, am);

        correo.ToLower();

        Console.WriteLine("Correo institucional: " + correo);
        
    }
}
