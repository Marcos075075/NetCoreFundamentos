using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreFundamentos
{
    internal class Class1Prueba
    {
        public static void MensajePrueba()
        {
            Console.WriteLine("Soy un metodo de prueba de la clase Class1Prueba");
        }

        public static string MensajeBievenido(string nombre)
        {
            return "Bienvenido " + nombre;
        }

        public static int Sumar(int numero1, int numero2)
        {
            return numero1 + numero2;
        }
    }
}
