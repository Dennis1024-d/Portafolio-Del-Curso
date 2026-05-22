using System;
using System.Collections.Generic;
using System.Text;

namespace L14_DJPD_1167724_Ejercicio1
{
    internal class Cuentas
    {
        string titular;
        string numeroCuenta;
        double saldo;

        public Cuentas(string titular, string numeroCuenta, double saldo)
        {
            this.titular = titular;
            this.numeroCuenta = numeroCuenta;
            this.saldo = saldo;
        }

        public void mostarInformacion()
        {
            Console.WriteLine(titular);
            Console.WriteLine(numeroCuenta);
            Console.WriteLine(saldo);
        }
        public void depositar(double monto)
        {
            saldo = saldo + monto;

            Console.WriteLine("Se depositaron Q." + monto);
            Console.WriteLine("Nuevo saldo: Q." + saldo);
        }
        public void retirar(double monto)
        {
            if (monto <= saldo)
            {
                saldo = saldo - monto;

                Console.WriteLine("Se retiraron Q." + monto);
                Console.WriteLine("Nuevo saldo: Q." + saldo);
            }
            else
            {
                Console.WriteLine("Fondos insuficientes");
            }

        }
}
}
