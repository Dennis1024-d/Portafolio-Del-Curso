using L14_DJPD_1167726_Ejercicio2;

Producto producto1 = new Producto("Pelota mundial", 4500, 10);
Producto producto2 = new Producto("katana", 150, 20);

producto1.mostrarInformacion();

Console.WriteLine();

producto1.vender(3);

Console.WriteLine();

producto1.reabastecer(5);

Console.WriteLine();

producto2.mostrarInformacion();