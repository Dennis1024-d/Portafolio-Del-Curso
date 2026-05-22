using L14_DJPD_1167724_Ejercicio1;

Cuentas cuenta1 = new Cuentas("Dennis", "001", 1000);
Cuentas cuenta2 = new Cuentas("Muichiro", "002", 500);

cuenta1.mostarInformacion();

Console.WriteLine();

cuenta1.depositar(200);

Console.WriteLine();

cuenta1.retirar(100);

Console.WriteLine();

cuenta2.mostarInformacion();

Console.WriteLine();

cuenta2.depositar(300);

Console.WriteLine();

cuenta2.retirar(100);
