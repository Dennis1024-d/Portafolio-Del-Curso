using System.Xml;

string nombre = "Dennis Jossue Palacios Diaz";
int carnet = 1167726;
int indice = 1;

Console.WriteLine("Nombre:" + nombre + "Carnet:" + carnet.ToString());

while (indice <= 20)
{
    if (indice % 2 == 0)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
    }
    else
    {
        Console.ForegroundColor= ConsoleColor.Green;
    }

        Console.WriteLine(indice);

    indice = indice +1;  
}
Console.ForegroundColor = ConsoleColor.White;
Console.ReadLine();