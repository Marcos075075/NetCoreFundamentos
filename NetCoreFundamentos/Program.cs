using NetCoreFundamentos;

Console.WriteLine("Hello, World CAMBIOOOOO!");

Console.WriteLine("Inicio de programa");
//Class1Prueba.MensajePrueba();
//Console.WriteLine("Dame tu nombre: ");
//string nombre = Console.ReadLine();

//string respuesta = Class1Prueba.MensajeBievenido(nombre);
//Console.WriteLine(respuesta);
//Console.WriteLine("Dame numero1: ");
//int num1 = int.Parse(Console.ReadLine());
//Console.WriteLine("Dame numero2: ");
//int num2 = int.Parse(Console.ReadLine());

//int suma = Class1Prueba.Sumar(num1, num2);
//Console.WriteLine("La suma de " + num1 + " y " + num2 + " es: " + suma);

//int numero = 0;
//string texto = "Hola Miercoles";

//texto = numero.ToString();
//float numeroDecimal = 4.5f;
//numero = (int)numeroDecimal;

//if (numero > 0)
//{
//    Console.WriteLine("Positivo");
//} else if (numero < 0)
//{
//    Console.WriteLine("Negativo");
//}
//else
//{
//    Console.WriteLine("Cero");
//}

//for (int i = 1; i <= 10; i++)
//{
//    Console.WriteLine("Valor de i: " + i);
//}

Console.WriteLine("Dame el dia: ");
int dia = int.Parse(Console.ReadLine());
Console.WriteLine("Dame el mes: ");
int mes = int.Parse(Console.ReadLine());
Console.WriteLine("Dame el año: ");
int anyo = int.Parse(Console.ReadLine());

string diaSemana = Class2DiaSemana.GetDiaSemana(dia, mes, anyo);

Console.WriteLine("El día de la semana es: " + diaSemana);

Console.WriteLine("Fin de programa");