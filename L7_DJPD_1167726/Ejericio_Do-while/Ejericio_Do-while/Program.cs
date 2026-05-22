int numero;
int i = 1;
Console.WriteLine("Ingrese un numero positivo y entero");
numero = int.Parse(Console.ReadLine());

Console.WriteLine("Los divisores son:");

do
{
	if (numero % i == 0)
	{
		Console.WriteLine(i);

	}
    i++;
} while (i <= numero);