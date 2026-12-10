using NetCoreFundamentos;
using TextCopy;
using LibreriasNetCore;

Console.WriteLine("Hello, World CAMBIOOOOO!");
Persona persona = new Persona();
persona.Nombre = "Alumno";
persona.Apellido = "Net Core";
persona.Edad = 26;
persona.Genero = TipoGenero.Hombre;
persona.Nacionalidad = Paises.España;
persona.Genero = (TipoGenero)1;
Console.WriteLine(persona.GetNombreCompleto());

Console.WriteLine("Nombre: " + persona.Nombre);
Console.WriteLine("Apellido: " + persona.Apellido);
Console.WriteLine("Edad: " + persona.Edad);
Console.WriteLine("Género: " + persona.Genero);
Console.WriteLine("Nacionalidad: " + persona.Nacionalidad);

//Console.WriteLine("Inicio de programa");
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

//Console.WriteLine("Dame el dia: ");
//int dia = int.Parse(Console.ReadLine());
//Console.WriteLine("Dame el mes: ");
//int mes = int.Parse(Console.ReadLine());
//Console.WriteLine("Dame el año: ");
//int anyo = int.Parse(Console.ReadLine());

//string diaSemana = Class2DiaSemana.GetDiaSemana(dia, mes, anyo);

//Console.WriteLine("El día de la semana es: " + diaSemana);

//Class3ClasesNetCore.ExecClaseDateTime();
//Class3ClasesNetCore.ExecClassChar();
//Class3ClasesNetCore.ExecClassString();


//Console.WriteLine("Dame un texto para invertir: ");
//string texto = Console.ReadLine();
//string texto = ClipboardService.GetText();
//string resultado = Class4ReverseString.ReverseString(texto);
//Console.WriteLine("Texto invertido: " + resultado);
//string resultado = Class4ReverseString.ReverseStringBuilder(texto);
//Console.WriteLine("Texto invertido: " + resultado);
//Console.WriteLine("Fin de programa");
//Class5Colecciones.GenerarColiccionNumeros();
//Console.ReadLine();