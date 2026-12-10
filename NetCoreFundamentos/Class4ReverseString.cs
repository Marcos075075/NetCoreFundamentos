using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace NetCoreFundamentos
{
    internal class Class4ReverseString
    {
        public static string ReverseString(string input)
        {
            Stopwatch krono = new Stopwatch();
            krono.Start();
            int longitud = input.Length;
            for (int i = 0; i < longitud; i++)
            {
                char letra = input[longitud - 1];
                input = input.Remove(longitud - 1, 1);
                input = input.Insert(i, letra.ToString());
            }
            krono.Stop();
            Console.WriteLine("Tiempo de ejecución: " + krono.ElapsedMilliseconds + " ms");
            return input;
        }

        public static string ReverseStringBuilder(string input)
        {
            Stopwatch krono = new Stopwatch();
            StringBuilder sb = new StringBuilder(input);
            krono.Start();
            int longitud = sb.Length;
            for (int i = 0; i < longitud; i++)
            {
                char letra = sb[longitud - 1];
                sb = sb.Remove(longitud - 1, 1);
                sb = sb.Insert(i, letra.ToString());
            }
            krono.Stop();
            Console.WriteLine("Tiempo de ejecución: " + krono.ElapsedMilliseconds + " ms");
            return sb.ToString();
        }
    }
}
