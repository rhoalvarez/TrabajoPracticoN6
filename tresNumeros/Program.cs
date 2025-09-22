using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese el primer número: ");
        int num1 = int.Parse(Console.ReadLine());

        Console.Write("Ingrese el segundo número: ");
        int num2 = int.Parse(Console.ReadLine());

        Console.Write("Ingrese el tercer número: ");
        int num3 = int.Parse(Console.ReadLine());

        // Llamamos a la función
        int[] ordenados = OrdenarTresNumeros(num1, num2, num3);

        Console.WriteLine("Números ordenados:");
        foreach (int n in ordenados)
        {
            Console.WriteLine(n);
        }
    }

    // Función que ordena tres números
    static int[] OrdenarTresNumeros(int a, int b, int c)
    {
        int[] arreglo = { a, b, c };
        Array.Sort(arreglo); // Usa el método para ordenar
        return arreglo;
    }
}
