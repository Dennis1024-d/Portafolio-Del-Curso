using System;
using System.Collections.Generic;
using System.Text;

namespace L14_DJPD_1167726_Ejercicio3
{
    internal class Estudiante
    {
        string nombre;
        int edad;
        string grado;
        double[] notas;

        public Estudiante(string nombre, int edad, string grado, double[] notas)
        {
            this.nombre = nombre;
            this.edad = edad;
            this.grado = grado;
            this.notas = notas;
        }

        public double calcularPromedio()
        {
            double suma = 0;

            for (int i = 0; i < notas.Length; i++)
            {
                suma += notas[i];
            }

            return suma / notas.Length;
        }

        public void mostrarInformacion()
        {
            Console.WriteLine(nombre);
            Console.WriteLine(edad + "años");
            Console.WriteLine("Grado: " + grado);
            Console.WriteLine("Promedio: " + calcularPromedio());
        }

        public void aprobar()
        {
            if (calcularPromedio() >= 61)
            {
                Console.WriteLine("Aprobó");
            }
            else
            {
                Console.WriteLine("No aprobo");
            }
        }

        public void agregarNota(double nuevaNota)
        {
            double[] nuevasNotas = new double[notas.Length + 1];

            for (int i = 0; i < notas.Length; i++)
            {
                nuevasNotas[i] = notas[i];
            }

            nuevasNotas[notas.Length] = nuevaNota;

            notas = nuevasNotas;

            Console.WriteLine("Nueva nota");
            Console.WriteLine("Nuevo promedio: " + calcularPromedio());
        }
    }
}

