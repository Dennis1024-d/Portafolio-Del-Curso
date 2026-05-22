//Problema 3
Console.WriteLine("Ingrese su puntuación (0.0, 0.4, 0.6: ");
double puntuacion = double.Parse(Console.ReadLine());

double dinero = 2400 * puntuacion;

if (puntuacion == 0.0)
{
    Console.WriteLine("Nivel: Inaceptable");
    Console.WriteLine("La cantidad será de: " + dinero);
}
else if (puntuacion == 0.4)
{
    Console.WriteLine("Nivel: Aceptable");
    Console.WriteLine("La cantidad será de: " + dinero);
}
else if (puntuacion >= 0.6)
{
    Console.WriteLine("Nivel: Meritorio");
    Console.WriteLine("La cantidad será de: " + dinero);
}
else
{
    Console.WriteLine("Puntuación no válida.");
}