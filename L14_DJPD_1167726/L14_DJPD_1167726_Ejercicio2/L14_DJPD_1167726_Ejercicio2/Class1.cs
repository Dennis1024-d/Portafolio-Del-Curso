using System;
using System.Collections.Generic;
using System.Text;

namespace L14_DJPD_1167726_Ejercicio2
{
    internal class Producto
    {
        string nombre;
        double precio;
        int cantidad;

        public Producto(string nombre, double precio, int cantidad)
        {
            this.nombre = nombre;
            this.precio = precio;
            this.cantidad = cantidad;
        }

        public void mostrarInformacion()
        {
            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("Precio:" + precio);
            Console.WriteLine("Cantidad: " + cantidad);
        }

        public void vender(int cantidadVendida)
        {
            if (cantidadVendida <= cantidad)
            {
                cantidad -= cantidadVendida;

                Console.WriteLine("Venta realizada");
                Console.WriteLine(cantidad);
            }
            else
            {
                Console.WriteLine("No hay suficiente stock");
            }
        }

        public void reabastecer(int cantidadNueva)
        {
            cantidad += cantidadNueva;

            Console.WriteLine("Stock agregado");
            Console.WriteLine(cantidad);
        }
    }
}
