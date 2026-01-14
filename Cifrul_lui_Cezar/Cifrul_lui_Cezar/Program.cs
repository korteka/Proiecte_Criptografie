using System;

class CaesarCipher
{
    static void Main()
    {
        Console.WriteLine("--- Cifrul lui Cezar ---");

        Console.Write("Introduceti textul: ");
        string text = Console.ReadLine();

        // 1. Criptare
        string criptat = Proceseaza(text, 3);
        Console.WriteLine($"\nText Criptat (+3): {criptat}");

        // 2. Decriptare
        string decriptat = Proceseaza(criptat, -3);
        Console.WriteLine($"Text Decriptat (-3): {decriptat}");

        // 3. Criptanaliza (Brute Force)
        Console.WriteLine("\n--- Criptanaliza (Toate variantele posibile) ---");
        Criptanaliza(criptat);

        Console.ReadKey();
    }

    // Functie comuna pentru Criptare si Decriptare
    static string Proceseaza(string input, int shift)
    {
        char[] buffer = input.ToCharArray();

        for (int i = 0; i < buffer.Length; i++)
        {
            char litera = buffer[i];

            if (char.IsLetter(litera))
            {
                // Determinam daca e litera mare sau mica pentru a pastra registrul
                char offset = char.IsUpper(litera) ? 'A' : 'a';

                // Aplicam formula: (x + n) mod 26
                // Adaugam +26 pentru a gestiona corect shift-urile negative (decriptarea)
                int pozitieNoua = (litera - offset + shift) % 26;
                if (pozitieNoua < 0) pozitieNoua += 26;

                buffer[i] = (char)(pozitieNoua + offset);
            }
            // Orice alt caracter (spatiu, cifra, semn punctuatie) ramane neschimbat
        }
        return new string(buffer);
    }

    // Incearca toate cele 25 de combinatii posibile
    static void Criptanaliza(string textCriptat)
    {
        for (int s = 1; s < 26; s++)
        {
            Console.WriteLine($"Shift {s:D2}: {Proceseaza(textCriptat, -s)}");
        }
    }
}
