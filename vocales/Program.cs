using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese una cadena de caracteres: ");
        string texto = Console.ReadLine();

        ContarVocales(texto);
    }

    // Función que cuenta las vocales
    static void ContarVocales(string cadena)
    {
        int a = 0, e = 0, i = 0, o = 0, u = 0;

        foreach (char c in cadena.ToLower()) // pasamos todo a minúscula para simplificar
        {
            switch (c)
            {
                case 'a': a++; break;
                case 'e': e++; break;
                case 'i': i++; break;
                case 'o': o++; break;
                case 'u': u++; break;
            }
        }

        Console.WriteLine($"Cantidad de 'a': {a}");
        Console.WriteLine($"Cantidad de 'e': {e}");
        Console.WriteLine($"Cantidad de 'i': {i}");
        Console.WriteLine($"Cantidad de 'o': {o}");
        Console.WriteLine($"Cantidad de 'u': {u}");
    }
}
