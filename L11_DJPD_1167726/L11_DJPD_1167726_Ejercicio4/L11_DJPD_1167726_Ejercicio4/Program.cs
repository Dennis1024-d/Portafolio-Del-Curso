using System;

class Program
{
    static void Pagos(string[] nom, double[] salario, double[] horas)
    {
        for (int i = 0; i < 6; i++)
        {
            double pago;

            if (horas[i] > 40)
            {
                double extras = horas[i] - 40;
                pago = (40 * salario[i]) + (extras * salario[i] * 1.5);
            }
            else
            {
                pago = horas[i] * salario[i];
            }

            Console.WriteLine(nom[i] + " - Pago: " + pago);
        }
    }

    static void Main()
    {
        string[] nombres = new string[6];
        nombres[0] = "Ana";
        nombres[1] = "Mario";
        nombres[2] = "Saul";
        nombres[3] = "Karla";
        nombres[4] = "Maria";
        nombres[5] = "Jose";

        double[] salario = new double[6];
        salario[0] = 100;
        salario[1] = 125.50;
        salario[2] = 98.65;
        salario[3] = 125;
        salario[4] = 132.50;
        salario[5] = 102.50;

        double[] horas = new double[6];

        for (int i = 0; i < 6; i++)
        {
            Console.WriteLine("Ingrese horas trabajadas de " + nombres[i]);
            horas[i] = double.Parse(Console.ReadLine());
        }

        Console.Clear();
        Console.WriteLine("Pagos semanales:");
        Pagos(nombres, salario, horas);
        Console.ReadKey();
    }
}