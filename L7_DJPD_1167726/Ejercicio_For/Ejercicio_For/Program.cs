int n;
int a = 0;
int b = 1;

Console.WriteLine("Ingrese el numero para la serie de Fibonacci");
n = int.Parse(Console.ReadLine());

Console.WriteLine("Serie de Fibonacci:");

for (int i = 0; i < n; i++)
{
    Console.WriteLine(a);

    int siguiente = a + b;
    a = b;
    b = siguiente;
}