using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculadora
{
    internal class Program
    {
        static void Main(string[] args)
        { //dentro de los subprograma tenemos funciones y procedimientos, funciones devuelven y procedimientos  no
            Console.WriteLine("Calculadora");
            Console.WriteLine("Ingrese un numeros;");
            int Num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese un numeros;");
            int Num2 = int.Parse(Console.ReadLine());
            MostrarOpciones(); // llamado a procedimiento que no retorna nada
            int respuesta = Sumar(Num1, Num2); // llamado a la funcion. es local a main
                                               //variables globales, se usan en cualquier parte, se define fuera del void main
                                               //variables locales, se usan dentro de un subprograma, se define dentro del void, usar mas locales

            switch (Console.ReadLine())//no necesito variable
            {
                case "1":
                    respuesta = Sumar(Num1, Num2);
                    Console.WriteLine("La suma es;  " + respuesta);
                    break;
                case "2":
                    respuesta = Restar(Num1, Num2); 
                    Console.WriteLine($"La resta es; {Restar(Num1, Num2)} " );// interpolar
                    break;
                        case "3":
                    respuesta = Multiplicacion(Num1, Num2);
                    Console.WriteLine("La multiplicacion es;  " + Multiplicacion(Num1, Num2));
                    break;
                    case "4":
                    respuesta = Division(Num1, Num2);
                    Console.WriteLine("La division es;  " + Division(Num1, Num2));
                    break;

            }

        }

        //funciones que retornan un valor
        static public int Sumar(int a, int b)
        {
            int resultado =  a + b; return resultado;
        } // fin de suma 


        static public int Restar(int a, int b)
        {
            return  a - b; 
        } // fin de resta


        static public int Multiplicacion(int a, int b)
        {
            return a * b;
        }// fin de multiplicacion


        static public int Division(int a, int b)
        {
           return a / b; 
        }// fin de division



        //procedimiento que no retorna nada
        static public void MostrarOpciones() // se usa void porque no retorna nada, no tendra parametros en esta caso, pero se puse usar
        {
            Console.WriteLine("_________________________________Menu____________________________");
            Console.WriteLine("1_ Suma");
            Console.WriteLine("2_ Resta");
            Console.WriteLine("3_ Multiplicacion");
            Console.WriteLine("4_ Division");
            Console.WriteLine("Seleccione una opcion");
        }// Elegir opciones
    }
}
