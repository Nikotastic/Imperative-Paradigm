// See https://aka.ms/new-console-template for more information

using System.Globalization;
using System.Runtime.Serialization.Formatters;
/* Escribe un programa que imprima “¡Hola, mundo!" en la consola
Console.WriteLine("Hello, World!"); */

/* Declara un int y un string, asignarles valores e imprímelos
string nombre = "Julian";
int edad = 12;
Console. WriteLine($"Hola soy {nombre} y tengo {edad} años");
*/

/* Convierte un string a mayúsculas y a minúsculas.
string description = "C# es un lenguaje que tiene bastante comunidad a pesar de los años";
string upperCaseDescription = description.ToUpper();
string lowerCaseDescription = description.ToLower();
Console.WriteLine($"esto es el texto en mayuscula {upperCaseDescription}, y este es el texto en minuscula {lowerCaseDescription}");
*/

/* Declara dos int, realizar suma, resta, multiplicación y división, y muestra los resultados.
 Declara dos int, realiza comparaciones de igualdad, desigualdad, mayor que y menor que,
 y muestra los resultados.
int num1 = 30;
int num2 = 46;

Console.WriteLine(num1 + num2);
Console.WriteLine(num1 - num2);
Console.WriteLine(num1 * num2);
Console.WriteLine(num1 / num2);
Console.WriteLine(num1 == num2);
Console.WriteLine(num1 != num2);
Console.WriteLine(num1 > num2);
Console.WriteLine(num1 < num2); */

/* Busca una palabra específica en un string y reemplazarla por otra.
string newMessege = description.Replace("comunidad", "gente");
Console.WriteLine(newMessege);
*/

/* Pide al usuario su nombre y edad, luego imprime un mensaje con esta información
Console.Write("Ingresa tu nombre: ");
string nombre1 = Console.ReadLine();
Console.Write("Inserte su edad: ");
string edad1 = Console.ReadLine();
int edad2 = int.Parse(edad1);

Console.WriteLine($"Su nombre es {nombre1} y su edad es {edad2}");
*/

/* Declara un int y escribe un programa que indique si es mayor, menor o igual a 10.
int numero4 = 56;

if (numero4 > 10)
{
    Console.WriteLine("El numero es mayor a 10");
} else if (numero4 < 10)
{
    Console.WriteLine("El numero es menor a 10");
}
else
{
    Console.WriteLine("El numero es igual a 10");
}
*/

/* Declara dos variables double, realiza suma, resta, multiplicación y división, y muestra los
resultados.
double numero5 = 34.53;
double numero6 = 2723.3;

Console.WriteLine(numero5 + numero6);
Console.WriteLine(numero5 - numero6);
Console.WriteLine(numero5 * numero6);
Console.WriteLine(numero5 / numero6);
*/

/* Declarar dos variables string, concatenarlas y mostrar el resultado
string texto1 = "Manolito es:";
string texto2 = "una persona";
Console.WriteLine($"{texto1}{texto2}");
*/

/* Declara una variable int, conviértela a double y muestra ambos valores.
int numero7 = 67;
double numero8 = numero7;
Console.WriteLine($"{numero8:F1}");
*/
/*  Escribe un programa que pida al usuario un número y muestre si es positivo, negativo o
 cero
Console.Write("Ingresa un numero: ");
string numeroConsolola = Console.ReadLine();
int numeroConsola = int.Parse(numeroConsolola);

if (numeroConsola >= 1)
{
    Console.WriteLine("El numero es positivo");
    
} else if (numeroConsola < 0){
    Console.WriteLine("El numero es negativo");
} else
{
    Console.WriteLine("El numero es 0");
}
*/

/* Usa un bucle for para imprimir los números del 1 al 10.
int numero9 = 9;
for (int i = 0; i <= numero9; i++)
{
    Console.WriteLine($"iteracion {i}");
}   
*/
/* Elimina los espacios en blanco al inicio y al final de un string, y formatea el string para que
 empiece con mayúscula y el resto en minúsculas.
string text1 = "hola Juan como se enceuentraaa ";
string trimmed = text1.Trim().ToLower();
string oneOper = char.ToUpper(trimmed[0]).ToString() + trimmed.Substring(1);

Console.WriteLine(oneOper);
*/
/* Escribe un programa que pida al usuario un número y muestre su tabla de multiplicar del 1
 al 10.

Console.Write("Ingresa un numero: ");
string numer= Console.ReadLine();
int numerConsole = int.Parse(numer);

Console.WriteLine($"TABLA DE MULTIPLICAR DE {numerConsole}");

for (int i = 0; i < 11; i++)
{
    Console.WriteLine($"{numerConsole} x {i} = {numerConsole * i}");
}
*/
/* Concatena dos strings y muestra la longitud de cada uno.

string textooo = text1 + description;
Console. WriteLine($"la longitud de {text1} y {description} es: {textooo.Length}");
*/
/* Extrae una subcadena de un string y muestra la subcadena y su longitud.
Console. WriteLine(textooo.Substring(50));
Console.WriteLine($"Longitud de la subcadena: {textooo.Substring(50).Length}");
*/
/* Escribe un programa que pida al usuario un número y muestre si es par o impar usando
 una condición if.

Console.Write("Ingresa un numero: ");
string numero = Console.ReadLine();
int numero3 = int.Parse(numero);

if (numero3 % 2 == 0)
{
    Console.WriteLine("El numero es par");
}
else
{
    Console.WriteLine("El numero es impar");
}
*/

/* Escribe un programa que pida al usuario que ingrese su nombre. Luego, verifica si el
 nombre ingresado no es nulo ni está vacío. Si el nombre es válido, muestra un mensaje de
 bienvenida; de lo contrario, muestra un mensaje de error. 
 
 Console. Write("Ingresa tu nombre:");
 string nombreP = Console.ReadLine();
 bool  nameeee = String.IsNullOrEmpty(nombreP);

if (nameeee)
{
    Console. WriteLine("No puede ingresar");
    return;
}
    
Console.WriteLine("bienvenida");
*/

/* Escribe un programa que pida al usuario su edad y muestre si es mayor o menor de edad
   usando if-else. */

/* Console.Write("Ingresa tu edad: ");
string edad3 = Console.ReadLine();
int edad6 = int.Parse(edad3);

if (edad6 > 18) {
    Console.WriteLine("Eres mayor de edad");
} else {
    Console.WriteLine("Eres menor de edad");
} */

/* Escribe un programa que pida al usuario un día de la semana (como número del 1 al 7) y
   muestre el nombre del día correspondiente usando switch. */

/* Console.Write("Ingresa un numero: ");
int dayOfWeek = int.Parse(Console.ReadLine());
switch (dayOfWeek)
{
       case 1:
           Console.WriteLine("Lunes");
           break;
       case 2:
           Console.WriteLine("Martes");
           break;
       case 3:
           Console.WriteLine("Miercoles");
           break;
       case 4:
           Console.WriteLine("Jueves");
           break;
       case 5:
           Console.WriteLine("Viernes");
           break;
       case 6:
           Console.WriteLine("Sabado");
           break;
       case 7:  
           Console.WriteLine("Domingo");
           break;
       default:
           Console.WriteLine("No existen mas dias"); 
           break;
}
    */
/* Escribe un programa que pida al usuario su equipo de nacionalidad, si es colombiana debe
   decirle que es nativo el país y si no lo es debe decir que es extranjeto (hacer ejercicio con
   operador ternario) */

/* Console.Write("Escribe el pais de su nacionalidad: ");
string pais = Console.ReadLine();
string resultado = (pais == "Colombiana") ? "Eres nativo" : "eres extranjero";
Console.WriteLine(resultado);
       */

/* Escribe un programa que pida al usuario tres números y muestre cuál es el mayor usando
   if-else. */

/* Console.Write("Digite un numero: ");
int nume1 = int.Parse(Console.ReadLine());
Console.Write("Digite un numero: ");
int nume2 = int.Parse(Console.ReadLine());
Console.Write("Digite un numero: ");
int nume3 = int.Parse(Console.ReadLine());

if (nume1 > nume2 && nume1 > nume3)
{
    Console.WriteLine($"el numero mayor es {nume1}");
} else if (nume2 > nume1 && nume2 > nume3)
{
    Console.WriteLine($"el numero mayor es {nume2}");
} Console.WriteLine($"el numero mayor es {nume3}"); */


/* Escribe un programa que pida al usuario que ingrese una contraseña. Verifica si la
   contraseña no es nula ni está vacía. Si la contraseña es válida, muestra un mensaje
   indicando que la contraseña es aceptada; de lo contrario, muestra un mensaje indicando
   que la contraseña no puede estar en blanco. */

/* Console.Write("Escribe una contraseña: ");
string contra =  Console.ReadLine();
bool validacion = string.IsNullOrEmpty(contra);
if (validacion)
{
    Console.WriteLine("Contraseña no valida, esta vacia");
    return;
} Console.WriteLine("Contraseña correcta"); */

/* Escribe un programa que pida al usuario un número del 1 al 12 y muestre el nombre del
   mes correspondiente usando switch. */

/* Console.Write("Digite un numero del 1 al 12: ");
int numeroMes = int.Parse(Console.ReadLine());

switch (numeroMes)
{
    case 1:
        Console.WriteLine("Enero");
        return;
    case 2:
        Console.WriteLine("Febrero");
        return; 
    case 3:
        Console.WriteLine("Marzo");
        return;
    case 4:
        Console.WriteLine("Abril");
        return;
    case 5:
        Console.WriteLine("Mayo");
        return;
    case 6:
        Console.WriteLine("Junio");
        return;
    case 7:
        Console.WriteLine("Julio");
        return;
    case 8:
        Console.WriteLine("Agosto");
        return;
    case 9:
        Console.WriteLine("Septiembre");
        return;
    case 10:
         Console.WriteLine("Octubre");
         return;
    case 11:
         Console.WriteLine("Noviembre");
         return;
    case 12:
         Console.WriteLine("Diciembre");
         return;
} */


/* Escribe un programa que pida al usuario una calificación numérica y muestre la letra
   correspondiente (A, B, C, D, F) usando if-else. */

/* Console.Write("Escribe una calificacion numerica: ");
var calificacion = Convert.ToDouble(Console.ReadLine());

if (calificacion == 5.0)
{
    Console.WriteLine("A");
} else if (calificacion >= 4.0)
{
    Console.WriteLine("B");
} else if (calificacion >= 3.0)
{
    Console.WriteLine("C");
} else if (calificacion >= 2.0)
{
    Console.WriteLine("D");
}
else
{
    Console.WriteLine("F");
} */

/* Escribe un programa que pida al usuario un carácter y determine si es una vocal o una
   consonante usando switch 

Console.Write("Escriba un caracter: ");
string caracter = Console.ReadLine();

switch (caracter)
{
    case "a":

    case "e":
        Console.WriteLine("Es una vocal");
        return;
    case "i":
        Console.WriteLine("Es una vocal");
        return;
    case "o":
        Console.WriteLine("Es una vocal");
        return;
    case "u":
        Console.WriteLine("Es una vocal");
        return;

    default:
        Console.WriteLine("Es una constante");
        return;
}
*/

/* Escribe un programa que pida al usuario dos números y muestre si son iguales o diferentes
usando if-else


Console.Write("Escribe un numero: ");
int numero10 = int.Parse(Console.ReadLine());
Console.Write("Escribe otro numero: ");
int numero11 = int.Parse(Console.ReadLine());

if (numero10 == numero11)
{
    Console.WriteLine("Son iguales");

}
else
{
    Console.WriteLine("Son diferentes");
}
*/

/* Escribe un programa que solicite al usuario que ingrese su dirección. Verifica si la dirección
no es nula, no está vacía y no consiste sólo en espacios en blanco. Si la dirección es válida,
muestra un mensaje de confirmación; de lo contrario, muestra un mensaje de error.


Console.Write("Escribe tu direccion: ");
string direccion = Console.ReadLine();
bool address = string.IsNullOrEmpty(direccion);

if (address)
{
    Console.WriteLine("Vualeva a ingresar la direccion");
}
else
{
    Console.WriteLine("Gracias por escribir su direccion");
}
*/

/*  Escribe un programa que pida al usuario un número y muestre si es positivo, negativo o
 cero
Console.Write("Ingresa un numero: ");
string numeroConsolola = Console.ReadLine();
int numeroConsola = int.Parse(numeroConsolola);

if (numeroConsola >= 1)
{
    Console.WriteLine("El numero es positivo");
    
} else if (numeroConsola < 0){
    Console.WriteLine("El numero es negativo");
} else
{
    Console.WriteLine("El numero es 0");
}
*/

/*  Escribe un programa que pida al usuario una letra y determine si es una vocal usando ifelse

Console.Write("Ingrese una letra: ");
string letra = Console.ReadLine();

if (letra == "a")
{
    Console.WriteLine("Es vocal");
}
else if (letra == "e")
{
    Console.WriteLine("Es vocal");
}
else if (letra == "i")
{
    Console.WriteLine("Es vocal");

}
else if (letra == "o")
{
    Console.WriteLine("Es vocal");
}
else if (letra == "u")
{
    Console.WriteLine("Es vocal");
}
else
{
    Console.WriteLine("NO es una vocal");
}
*/


/* Escribe un programa que pida al usuario una temperatura en grados Celsius y determine si
es caliente (mayor a 30), templada (entre 10 y 30) o fría (menor a 10) usando if-else

Console.Write("Escriba una temperatura en Grados Celsius (°C): ");
int temperatura = int.Parse(Console.ReadLine());

if (temperatura > 30)
{
    Console.WriteLine($"La temperatura esta caliente: {temperatura}°C.");
}
else if (temperatura >= 10 && temperatura <= 30)
{
    Console.WriteLine($"La temperatura esta templada: {temperatura}°C");
}
else
{
    Console.WriteLine($"La temperatura esta fria: {temperatura}°C");
}
*/

/* Escribe un programa que pida al usuario un año y determine si es un año bisiesto usando
if-else.

Console.Write("Escribe un año: ");
int año = int.Parse(Console.ReadLine());

if (año % 4 == 0)
{
    Console.WriteLine("Es un año bisiesto");
}
else
{
    Console.WriteLine("No es un año bisiesto");
}*/

/* Escribe un programa que pida al usuario que ingrese un valor. Verifica si el valor ingresado
no es nulo, no está vacío y no contiene solo espacios en blanco. Si la entrada es válida,
muestra el valor; de lo contrario, pide al usuario que ingrese un valor válido. 

Console.Write("Ingresa un valor: ");
string value = Console.ReadLine();
bool validation = string.IsNullOrEmpty(value);

if (validation)
{
    Console.WriteLine("Ingrese un valor valido");
}
else
{
    Console.WriteLine("Ingrese un valor valido");
    Console.WriteLine($"Su valor es: {value}");
}
*/
/* Escribe un programa que pida al usuario un número del 1 al 7 y determine si es un día
laborable o de fin de semana usando switch. 

Console.Write("Digite un numero del 1 al 7: ");
string numero = Console.ReadLine();

switch (numero)
{
    case "1":
        Console.WriteLine("Es lunes, es dia de laburo");
        break;
    case "2":
        Console.WriteLine("Es martes, es dia de laburo");
        break;
    case "3":
        Console.WriteLine("Es miercoles, es dia de laburo");
        break;
    case "4":
        Console.WriteLine("Es jueves, es dia de laburo");
        break;
    case "5":
        Console.WriteLine("Es viernes, es dia de laburo");
        break;
    case "6":
        Console.WriteLine("Es sabado, no es dia de laburo, descansa");
        break;
    case "7":
        Console.WriteLine("Es domingo, no es dia de laburo, descansa");
        break;
    default:
        Console.WriteLine("No es un numero valido");
        break;

    
}*/

/* Escribe un programa que imprima los números del 1 al 100 usando un ciclo for.

int numeros = 100;
for (int i = 1; i <= numeros; i++){
    Console.WriteLine($"{i}");
}

*/

/* Escribe un programa que solicite al usuario un número entero positivo e imprima todos los
números pares desde 1 hasta ese número usando un ciclo for. 

Console.Write("Ingrese un entero positivo: ");
int entero = int.Parse(Console.ReadLine());

for (int i = 1; i <= entero;i++)
{
    if (i % 2 == 0)
    {
        Console.WriteLine(i);
    }
}

*/

/* Escribe un programa que pida al usuario un número entero positivo e imprima la tabla de
multiplicar de ese número del 1 al 10 usando un ciclo for. 

Console.Write("Ingrese un entero positivo: ");
int entero = int.Parse(Console.ReadLine());

for (int i = 1; i < 11; i++)
{
    Console.WriteLine($"{entero} x {i} = {entero * i}");
}
*/

/* Escribe un programa que genere un número aleatorio entre 1 y 100. Pídele al usuario que
adivine el número. Muestra un mensaje indicando si el número ingresado es demasiado
alto, demasiado bajo o correcto. Continúa pidiendo al usuario que adivine hasta que
adivine correctamente usando un ciclo do-while. 

Random random = new Random();

int numeroAeleatorio = random.Next(1, 101);
int numero;

do
{
    Console.Write("Intenta adivinar el numero: ");
    numero = int.Parse(Console.ReadLine());
    if (numero > numeroAeleatorio)
    {
        Console.WriteLine("Demasiado alto");
    }
    else if (numero < numeroAeleatorio)
    {
        Console.WriteLine("Demasiado bajo");
    }
} while (numero != numeroAeleatorio);
    Console.WriteLine("Correcto");
*/

/* Escribe un programa que solicite al usuario un número entero positivo e imprima todos los
números impares desde ese número hasta 1 usando un ciclo while.

Console.Write("Ingrese un entero positivo: ");
int entero = int.Parse(Console.ReadLine());

while (entero >= 1)
{
    if (entero % 2 != 0)
    {
        Console.WriteLine(entero);
    }
    entero--;
}
*/

/* Escribe un programa que solicite al usuario una contraseña. Si la contraseña ingresada no
es "secreta", sigue pidiendo al usuario que ingrese la contraseña hasta que sea correcta
usando un ciclo while. 

Console.Write("Ingrese una password: ");
string password = Console.ReadLine();
while (password != "secreta")
{
    Console.WriteLine("Contraseña incorrecta, intente nuevamente");
    Console.Write("Ingrese una password: ");
    password = Console.ReadLine();
   
} Console.WriteLine("Contraseña correcta"); */


/* Escribe un programa que solicite al usuario un número entero positivo e imprima la
secuencia de Fibonacci hasta ese número usando un ciclo for. 

Console.Write("Ingrese un entero positivo: ");
int entero = int.Parse(Console.ReadLine());

int a = 0;
int b = 1;

for (; a < entero;)
{
    Console.WriteLine(a);
    int temp = a + b;
    a = b;                 
    b = temp;
}

*/


/* Escribe un programa que solicite al usuario un número entero positivo e imprima si el
número es primo o no usando un ciclo for 

Console.Write("Ingrese un entero positivo: ");
int entero = int.Parse(Console.ReadLine());

for (int i = 2; i <= entero / 2; i++)
{
    if (entero % i == 0)
    {
        Console.WriteLine("No es primo");
        return;
    }
} */

/* Escribe un programa que solicite al usuario una palabra y luego imprima cada letra de la
palabra en una línea separada usando un ciclo foreach. 

Console.Write("Escribe una palabra: ");
string palabra = Console.ReadLine();

char[] palabraChars = palabra.ToCharArray();

foreach (char letra in palabraChars)
{
    Console.WriteLine(letra); // Salto de línea después de cada letra
}

*/

/* Escribe un programa que solicite al usuario un número entero positivo e imprima la suma
de todos los números desde 1 hasta ese número usando un ciclo for. 

Console.Write("Ingresa un número entero positivo: ");
int numero = int.Parse(Console.ReadLine());

if (numero > 0)
{
    int suma = 0;
    for (int i = 1; i <= numero; i++)
    {
        suma += i; 
    }
    Console.WriteLine($"La suma de los números desde 1 hasta {numero} es: {suma}");
}
else
{
    Console.WriteLine("Por favor, ingresa un número entero positivo.");
}
*/


string text = "hello world";
Console.WriteLine($"COntiene (\"hello \"): {text.Contains("hello")}");