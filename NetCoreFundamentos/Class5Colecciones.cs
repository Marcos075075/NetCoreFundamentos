using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreFundamentos
{
    internal class Class5Colecciones
    {
        public static void GenerarColiccionNumeros()
        {
            List<int> numeros = new List<int>();
            int suma = 0;

            for (int i = 0; i <= 5; i++)
            {
                numeros.Add(Random.Shared.Next(1, 10001));
            }

            foreach (var num in numeros)
            {
                Console.WriteLine("Número: " + num);
            }
            Console.WriteLine("Suma de los números: " + numeros.Sum());
            Console.WriteLine("Numero mas grande: " + numeros.Max());
            Console.WriteLine("Numero mas pequeño: " + numeros.Min());
        }
    }
}
