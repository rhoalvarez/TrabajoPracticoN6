using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese una cadena: ");
        string texto = Console.ReadLine();

        if (EsPalindromo(texto))
        {
            Console.WriteLine("Es un palíndromo.");
        }
        else
        {
            Console.WriteLine("No es un palíndromo.");
        }
    }

    static bool EsPalindromo(string cadena)
    {
        // Normalizamos: minúsculas y sin espacios
        string limpia = cadena.ToLower().Replace(" ", "");

        // Invertimos la cadena
        char[] arr = limpia.ToCharArray();
        Array.Reverse(arr);
        string invertida = new string(arr);

        // Comparamos
        return limpia == invertida;
    }
}
