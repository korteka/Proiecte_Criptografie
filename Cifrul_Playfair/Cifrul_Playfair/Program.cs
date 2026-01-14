using System;
using System.Text;
using System.Linq;
using System.Collections.Generic;

class PlayfairCipher
{
    private static char[,] keyMatrix = new char[5, 5];
    private const string Alphabet = "ABCDEFGHIKLMNOPQRSTUVWXYZ"; // J este omis

    static void Main()
    {
        Console.WriteLine("--- Cifrul Playfair ---");

        Console.Write("Introduceti cuvantul cheie (fara J): ");
        string key = Console.ReadLine().ToUpper().Replace("J", "I");

        GenerareMatriceCheie(key);
        AfiseazaMatrice();

        Console.Write("\nIntroduceti textul clar (fara J, spatii eliminate automat): ");
        string plaintext = Console.ReadLine().ToUpper().Replace("J", "I").Replace(" ", "");

        // Pregatire text clar pentru criptare (impartire in diagrame)
        string processedPlaintext = PregatesteTextClar(plaintext);
        Console.WriteLine($"Text clar procesat: {processedPlaintext}");

        // 1. Criptare
        string ciphertext = Cripteaza(processedPlaintext);
        Console.WriteLine($"\nText Criptat: {ciphertext}");

        // 2. Decriptare
        string decryptedtext = Decripteaza(ciphertext);
        // Scoatem 'X'-urile adaugate la criptare pentru un text decriptat mai curat
        decryptedtext = CurataTextDecriptat(decryptedtext, processedPlaintext.Length);
        Console.WriteLine($"Text Decriptat: {decryptedtext}");

        Console.WriteLine("\n--- Note Criptanaliza Playfair ---");
        Console.WriteLine("Criptanaliza este mult mai complexa decat la cele monoalfabetice. Se bazeaza pe:");
        Console.WriteLine("1. Identificarea diagramelor (perechi de litere) cu frecventa mare.");
        Console.WriteLine("2. Analiza pattern-urilor repetate.");
        Console.WriteLine("3. Ghicirea unor diagrame comune si incercarea de a reconstrui matricea.");
        Console.WriteLine("Este un cifru istoric, nu ofera securitate moderna.");

        Console.ReadKey();
    }

    static void GenerareMatriceCheie(string key)
    {
        // Construim un string unic din cheie si restul alfabetului
        string tempKey = key.Distinct().Aggregate("", (s, c) => s + c);
        string finalKey = tempKey + string.Join("", Alphabet.Where(c => !tempKey.Contains(c)));

        int k = 0;
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                keyMatrix[i, j] = finalKey[k++];
            }
        }
    }

    static void AfiseazaMatrice()
    {
        Console.WriteLine("\nMatricea cheie:");
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                Console.Write(keyMatrix[i, j] + " ");
            }
            Console.WriteLine();
        }
    }

    static string PregatesteTextClar(string text)
    {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < text.Length; i++)
        {
            sb.Append(text[i]);
            if (i + 1 < text.Length)
            {
                if (text[i] == text[i + 1])
                {
                    sb.Append('X'); // Inseram 'X' daca sunt doua litere identice
                }
            }
        }
        if (sb.Length % 2 != 0)
        {
            sb.Append('X'); // Adaugam 'X' la final daca lungimea e impara
        }
        return sb.ToString();
    }

    static string Cripteaza(string text)
    {
        StringBuilder ciphertext = new StringBuilder();
        for (int i = 0; i < text.Length; i += 2)
        {
            char char1 = text[i];
            char char2 = text[i + 1];

            (int r1, int c1) = GasestePozitie(char1);
            (int r2, int c2) = GasestePozitie(char2);

            // Regula 1: Aceeasi linie
            if (r1 == r2)
            {
                ciphertext.Append(keyMatrix[r1, (c1 + 1) % 5]);
                ciphertext.Append(keyMatrix[r2, (c2 + 1) % 5]);
            }
            // Regula 2: Aceeasi coloana
            else if (c1 == c2)
            {
                ciphertext.Append(keyMatrix[(r1 + 1) % 5, c1]);
                ciphertext.Append(keyMatrix[(r2 + 1) % 5, c2]);
            }
            // Regula 3: Dreptunghi (colturi opuse)
            else
            {
                ciphertext.Append(keyMatrix[r1, c2]);
                ciphertext.Append(keyMatrix[r2, c1]);
            }
        }
        return ciphertext.ToString();
    }

    static string Decripteaza(string text)
    {
        StringBuilder plaintext = new StringBuilder();
        for (int i = 0; i < text.Length; i += 2)
        {
            char char1 = text[i];
            char char2 = text[i + 1];

            (int r1, int c1) = GasestePozitie(char1);
            (int r2, int c2) = GasestePozitie(char2);

            // Regula 1: Aceeasi linie (decriptare: -1)
            if (r1 == r2)
            {
                plaintext.Append(keyMatrix[r1, (c1 - 1 + 5) % 5]);
                plaintext.Append(keyMatrix[r2, (c2 - 1 + 5) % 5]);
            }
            // Regula 2: Aceeasi coloana (decriptare: -1)
            else if (c1 == c2)
            {
                plaintext.Append(keyMatrix[(r1 - 1 + 5) % 5, c1]);
                plaintext.Append(keyMatrix[(r2 - 1 + 5) % 5, c2]);
            }
            // Regula 3: Dreptunghi (colturi opuse - ramane la fel)
            else
            {
                plaintext.Append(keyMatrix[r1, c2]);
                plaintext.Append(keyMatrix[r2, c1]);
            }
        }
        return plaintext.ToString();
    }

    static (int row, int col) GasestePozitie(char c)
    {
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if (keyMatrix[i, j] == c)
                {
                    return (i, j);
                }
            }
        }
        return (-1, -1); // Nu ar trebui sa se intample daca textul e pre-procesat corect
    }

    // Curata textul decriptat de 'X'-urile adaugate la padding
    static string CurataTextDecriptat(string decrypted, int originalLength)
    {
        StringBuilder sb = new StringBuilder();
        int xCount = 0;

        // Numara X-urile adaugate in originalul pre-procesat
        for (int i = 0; i < originalLength - 1; i++)
        {
            if (originalLength % 2 != 0 && i == originalLength - 1 && decrypted[i] == 'X')
            {
                // Nu facem nimic, este ultimul X adaugat la padding
            }
            else if (decrypted[i] == decrypted[i + 1] && decrypted[i + 1] == 'X')
            {
                // Aceeasi litera dubla, X-ul a fost inserat artificial
            }
            else
            {
                sb.Append(decrypted[i]);
            }
        }

       
        string cleaned = decrypted.Replace("X", ""); // O abordare simpla dar nu perfecta
        if (decrypted.EndsWith("X") && originalLength % 2 != 0)
        { // Daca originalul avea lungime impara
            cleaned = cleaned.Substring(0, cleaned.Length - 1); // Stergem ultimul X
        }
        return cleaned;


    }
}