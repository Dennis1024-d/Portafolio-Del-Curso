using System;
 
class Program
{

    static bool Traductor(string palabra, string [] español, string[] Ingles, string [] Italiano)
    {
        for (int i = 0; i < 5; i++)
        {
            if (palabra == español[i])
            {
                Console.WriteLine(español[i] + ", " + Ingles[i] + ", " + Italiano[i]);
                return true;
            }
        }
        Console.WriteLine("La palabra no corresponde a la lección actual");
        return false;

    }

    static void Main()
    {
        string [] español = new string[5];
        español[0] = "rojo";
        español[1] = "azul";
        español[2] = "amarillo";
        español[3] = "blanco";
        español[4] = "verde";

        string[] ingles = new string[5];
        ingles[0] = "red";
        ingles[1] = "blue";
        ingles[2] = "yellow";
        ingles[3] = "white";
        ingles[4] = "green";

        string[] italiano = new string[5];
        italiano[0] = "rosso";
        italiano[1] = "blu";
        italiano[2] = "giallo";
        italiano[3] = "bianco";
        italiano[4] = "verde";

        int menu;
        do
        {
        Console.Clear();

        Console.WriteLine("Traduccion de palabras");
        Console.WriteLine("Precione 1 para practicar leccion");
        Console.WriteLine("Precione 2 para terminar leccion");
        menu = int.Parse(Console.ReadLine());

            switch (menu)
            {
                case 1:
                    
                    Console.WriteLine("Ingrese una palabra en español para traducir al ingles e italiano");
                    string texto = Console.ReadLine().ToLower();
                    Console.WriteLine("la Traduccion es:");
                    Traductor(texto, español, ingles, italiano);
                    Console.ReadKey();
                    break;
                case 2:
                    Console.WriteLine("Salio del programa");
                    break;
            }
            
        } while (menu != 2);
        


    }
}

    
