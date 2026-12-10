using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreFundamentos
{
    internal class Class3ClasesNetCore
    {
        public static void ExecClaseDateTime()
        {
            DateTime fecha = DateTime.Now;
            Console.WriteLine("Fecha actual: " + fecha);
            Console.WriteLine("Año: " + fecha.Year);
            Console.WriteLine("Mes: " + fecha.Month);
            Console.WriteLine("Día: " + fecha.Day);

            fecha = fecha.AddDays(31);
            Console.WriteLine("Fecha + 31 días: " + fecha);
            Console.WriteLine("Fecha larga: " + fecha.ToLongDateString());

            Console.WriteLine("El año 2035 es bisiesto? " + DateTime.IsLeapYear(2035));
        }

        public static void ExecClassChar()
        {
            char letra = 'a';
            Console.WriteLine("Letra: " + letra + " es un digito? " + char.IsDigit(letra));
            Console.WriteLine("Letra: " + letra + " es una letra? " + char.IsLetter(letra));
            Console.WriteLine("Letra: " + letra + " es un simbolo? " + char.IsSymbol(letra));
            Console.WriteLine("Letra: " + letra + " es puntuacion? " + char.IsPunctuation(letra));
        }

        public static void ExecClassString()
        {
            string texto = "Net Core Navidad";
            Console.WriteLine("Texto: " + texto);
            Console.WriteLine("Longitud: " + texto.Length);
            Console.WriteLine("Mayusculas: " + texto.ToUpper());
            Console.WriteLine("Minusculas: " + texto.ToLower());
            Console.WriteLine("Contiene 'Mundo'? " + texto.Contains("Mundo"));
            Console.WriteLine("Contiene 'mundo'? " + texto.Contains("mundo"));
            Console.WriteLine("El primer caracter es: " + texto[0]);
            Console.WriteLine("El ultimo caracter es: " + texto[texto.Length - 1]);

            int posicion = texto.IndexOf("Mundo");
            Console.WriteLine("La posicion de 'Mundo' es: " + posicion);

            string subtexto = texto.Substring(5, 5);
            Console.WriteLine("El subtexto es: " + subtexto);

            int pos = texto.IndexOf("e");
            Console.WriteLine("La posicion de 'e' es: " + pos); //1
            pos = texto.IndexOf("e", 3);
            Console.WriteLine("La posicion de 'e' esta en la posicion: " + pos); //7
        }
    }
}
