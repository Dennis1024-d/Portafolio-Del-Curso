// Problema 4 - Conversor de Temperaturas

Console.WriteLine("Seleccione una opción para realizar la convercion (1-3): ");
Console.WriteLine("1. De Celsius a Fahrenheit");
Console.WriteLine("2. De Fahrenheit a Celsius");
Console.WriteLine("3. De Celsius a Kelvin");

int opcion = int.Parse(Console.ReadLine());

Console.Write("Ingrese la temperatura: ");
double temperatura = double.Parse(Console.ReadLine());

double resultado = 0;

if (opcion == 1)
{
    resultado = (temperatura * 9 / 5) + 32;
    Console.WriteLine("Resultado: " + resultado + " °F");
}
else if (opcion == 2)
{
    resultado = (temperatura - 32) * 5 / 9;
    Console.WriteLine("Resultado: " + resultado + " °C");
}
else if (opcion == 3)
{
    resultado = temperatura + 273.15;
    Console.WriteLine("Resultado: " + resultado + " K");
}
else
{
    Console.WriteLine("Opción no válida.");
}
