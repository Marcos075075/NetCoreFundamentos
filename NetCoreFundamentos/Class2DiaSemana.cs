using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreFundamentos
{
    internal class Class2DiaSemana
    {
        public static string GetDiaSemana(int dia, int mes, int anyo)
        {
            if (mes == 1)
            {
                anyo--;
                mes = 13;
            }
            else if (mes == 2)
            {
                anyo--;
                mes = 14;
            }

            int op1 = ((mes + 1) * 3) / 5;
            int op2 = anyo / 4;
            int op3 = anyo / 100;
            int op4 = anyo / 400;
            int op5 = dia + (mes * 2) + anyo + op1 + op2 - op3 + op4 + 2;
            int op6 = op5 / 7;
            int op7 = op5 - (op6 * 7);

            switch (op7)
            {
                case 0:
                    return "Sabado";
                case 1:
                    return "Domingo";
                case 2:
                    return "Lunes";
                case 3:
                    return "Martes";
                case 4:
                    return "Miercoles";
                case 5:
                    return "Jueves";
                case 6:
                    return "Viernes";
                default:
                    return "Error";
            }
            
        }
    }
}
