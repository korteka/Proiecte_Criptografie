using System;
using System.Collections.Generic;
using System.Linq;

class MonoalphabeticCipher
{
    private const string Alfabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    static void Main()
    {
        // Generăm o cheie aleatorie (permutare)
        string cheie = GenerareCheie();
        Console.WriteLine($"Alfabet: {Alfabet}");
        Console.WriteLine($"Cheie:   {cheie}");

        Console.Write("\nIntroduceti textul: ");
        string plaintext = Console.ReadLine().ToUpper();

        // 1. Criptare
        string ciphertext = Cripteaza(plaintext, cheie);
        Console.WriteLine($"Criptat: {ciphertext}");

        // 2. Decriptare
        string decriptat = Decripteaza(ciphertext, cheie);
        Console.WriteLine($"Decriptat: {decriptat}");

        // 3. Criptanaliza (Statistică)
        AnalizaFrecventa(ciphertext);
    }

    static string GenerareCheie()
    {
        char[] chars = Alfabet.ToCharArray();
        Random rnd = new Random();
        return new string(chars.OrderBy(x => rnd.Next()).ToArray());
    }

    static string Cripteaza(string text, string cheie)
    {
        char[] rez = new char[text.Length];
        for (int i = 0; i < text.Length; i++)
        {
            int index = Alfabet.IndexOf(text[i]);
            rez[i] = (index != -1) ? cheie[index] : text[i];
        }
        return new string(rez);
    }

    static string Decripteaza(string text, string cheie)
    {
        char[] rez = new char[text.Length];
        for (int i = 0; i < text.Length; i++)
        {
            int index = cheie.IndexOf(text[i]);
            rez[i] = (index != -1) ? Alfabet[index] : text[i];
        }
        return new string(rez);
    }

    static void AnalizaFrecventa(string ciphertext)
    {
        Console.WriteLine("\n--- Statistici Criptanaliza (Frecventa Literelor) ---");
        var statistica = ciphertext.Where(char.IsLetter)
                                   .GroupBy(c => c)
                                   .Select(g => new { Litera = g.Key, Count = g.Count() })
                                   .OrderByDescending(g => g.Count);

        foreach (var item in statistica)
        {
            double procent = (double)item.Count / ciphertext.Count(char.IsLetter) * 100;
            Console.WriteLine($"{item.Litera}: {item.Count} aparitii ({procent:F2}%)");
        }
    }
}
