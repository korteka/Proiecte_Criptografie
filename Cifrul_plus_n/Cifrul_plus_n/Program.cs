using System;

class GeneralCaesarCipher
{
    static void Main()
    {
        Console.WriteLine("--- Cifrul cu deplasare n ---");

        // 1. Citirea cheii n
        Console.Write("Introduceti valoarea cheii n (0-25): ");
        if (!int.TryParse(Console.ReadLine(), out int n)) n = 0;
        n %= 26; // Ne asigurăm că n este în spațiul cheilor

        Console.Write("Introduceti textul: ");
        string plaintext = Console.ReadLine();

        // 2. Criptare
        string ciphertext = Proceseaza(plaintext, n);
        Console.WriteLine($"\nCiphertext: {ciphertext}");

        // 3. Decriptare
        string decrypted = Proceseaza(ciphertext, -n);
        Console.WriteLine($"Decriptat cu cheia {n}: {decrypted}");

        // 4. Criptanaliza (Brute Force)
        Console.WriteLine("\n--- Incepe Criptanaliza ---");
        Criptanaliza(ciphertext);

        Console.ReadKey();
    }

    static string Proceseaza(string input, int shift)
    {
        char[] output = new char[input.Length];

        for (int i = 0; i < input.Length; i++)
        {
            char c = input[i];

            if (char.IsLetter(c))
            {
                char offset = char.IsUpper(c) ? 'A' : 'a';
                // Formula: (pozitie + shift) mod 26
                int p = (c - offset + shift) % 26;
                if (p < 0) p += 26; // Corecție pentru numere negative la decriptare

                output[i] = (char)(p + offset);
            }
            else
            {
                output[i] = c; // Caracterele care nu sunt litere rămân nemodificate
            }
        }
        return new string(output);
    }

    static void Criptanaliza(string ciphertext)
    {
        // Încercăm toate cele 26 de variante (inclusiv 0)
        for (int i = 0; i < 26; i++)
        {
            string varianta = Proceseaza(ciphertext, -i);
            Console.WriteLine($"n = {i:D2}: {varianta}");
        }
    }
}
