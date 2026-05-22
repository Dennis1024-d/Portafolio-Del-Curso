using L14_DJPD_1167726_Ejercicio3;

double[] notas1 = { 80, 70, 90 };
double[] notas2 = { 50, 60, 55 };

Estudiante estudiante1 = new Estudiante("Luis", 17, "5to", notas1);
Estudiante estudiante2 = new Estudiante("Eduardo", 16, "4to", notas2);

estudiante1.mostrarInformacion();
estudiante1.aprobar();

Console.WriteLine();

estudiante2.mostrarInformacion();
estudiante2.aprobar();

Console.WriteLine();

estudiante2.agregarNota(90);

Console.WriteLine();

estudiante2.mostrarInformacion();