//Desafio1
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;

Console.WriteLine("Ingrese un numero");
int numero = int.Parse(Console.ReadLine());

if (numero > 0)
{
    Console.WriteLine("El número es positivo");
}
else if (numero < 0)
{
    Console.WriteLine("El número es negativo");
}
else
{
    Console.WriteLine("El número es cero");
}
//desafio2
Console.WriteLine("Ingrese el año");
int ano = int.Parse(Console.ReadLine());

if (ano % 400 == 0)
{
    Console.WriteLine("El año es bisiesto");
}
else if (ano % 4 == 0 && ano % 100 != 0)
{
    Console.WriteLine("El año es bisiesto");
}
else
{
    Console.WriteLine("El año no es bisiesto");
}
//Desafio 3
Console.WriteLine("Ingrese su salario");
double salario = double.Parse(Console.ReadLine());
Console.WriteLine("Tiene multa?");
bool multa = bool.Parse(Console.ReadLine());

if (salario >= 500.01 && salario <= 1000)
{
    if (multa)
    {
        Console.WriteLine("El monto será de Q20");
    }
    else
    {
        Console.WriteLine("El monto será de Q10");
    }
}
else if (salario >= 1000.01 && salario <= 3000)
{
    if (multa)
    {
        Console.WriteLine("El monto será de Q30");
    }
    else
    {
        Console.WriteLine("El monto será de Q15");
    }
}
else if (salario >= 3000.01 && salario <= 6000)
{
    if (multa)
    {
        Console.WriteLine("El monto será de Q100");
    }
    else
    {
        Console.WriteLine("El monto será de Q50");
    }
}
else if (salario >= 6000.01 && salario <= 9000)
{
    if (multa)
    {
        Console.WriteLine("El monto será de Q75");
    }
    else
    {
        Console.WriteLine("El monto será de Q150");
    }
}
else if (salario >= 9000.01 && salario <= 12000)
{
    if (multa)
    {
        Console.WriteLine("El monto será de Q100");
    }
    else
    {
        Console.WriteLine("El monto será de Q200");
    }
}
else if (salario >= 12000.01)
{
    if (multa)
    {
        Console.WriteLine("El monto será de Q150");
    }
    else
    {
        Console.WriteLine("El monto será de Q300");
    }
}
//Desafio 4
Console.WriteLine("Ingrese la cantidad de horas:");
int horas = int.Parse(Console.ReadLine());

int total_horas = horas * 10;
Console.WriteLine("El total a pagar es: Q" + total_horas);

Console.WriteLine("Ingrese el monto con el que pagará:");
int pago = int.Parse(Console.ReadLine());

if (pago < total_horas)
{
    Console.WriteLine("Error: el monto ingresado es menor al total a pagar.");
}
else if (pago == total_horas)
{
    Console.WriteLine("Pago exacto. No se requiere cambio.");
}
else if (pago > total_horas)
{
    int vuelto = pago - total_horas;
    Console.WriteLine("El vuelto es: Q" + vuelto);

    Console.WriteLine("Billetes entregados:");

    int billete_100 = vuelto / 100;
    vuelto = vuelto % 100;
    Console.WriteLine("Q100: " + billete_100);

    int billete_50 = vuelto / 50;
    vuelto = vuelto % 50;
    Console.WriteLine("Q50: " + billete_50);

    int billete_20 = vuelto / 20;
    vuelto = vuelto % 20;
    Console.WriteLine("Q20: " + billete_20);

    int billete_10 = vuelto / 10;
    vuelto = vuelto % 10;
    Console.WriteLine("Q10: " + billete_10);

    int billete_5 = vuelto / 5;
    vuelto = vuelto % 5;
    Console.WriteLine("Q5: " + billete_5);

    int billete_1 = vuelto;
    Console.WriteLine("Q1: " + billete_1);        
}