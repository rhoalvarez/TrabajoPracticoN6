using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese una palabra: ");
        string palabra = Console.ReadLine();

        MostrarConGuiones(palabra);
    }

    // Procedimiento que muestra las letras separadas por guiones
    static void MostrarConGuiones(string palabra)
    {
        for (int i = 0; i < palabra.Length; i++)
        {
            Console.Write(palabra[i]);
            if (i < palabra.Length - 1) // Para no poner guion al final
            {
                Console.Write("-");
            }
        }
        Console.WriteLine(); // salto de línea al terminar
    }
}

