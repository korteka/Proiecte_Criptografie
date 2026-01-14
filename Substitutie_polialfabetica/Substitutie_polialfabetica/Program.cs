using System;
using System.Text;

class VigenerePolialfabetic
{
    // Definim cele 3 alfabete din enunț
    private static readonly string AlfabetClar = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private static readonly string[] AlfabeteSubstitutie = {
        "FRQSPYMHNJOELKDVAGXTIWBUZC", // Alfabet 1
        "SWZCINJTELAFQUMKPXDOVBRGHY", // Alfabet 2
        "CITYWLNZEVOMQGUPJFXBRAHSKD"  // Alfabet 3
    };

    static void Main()
    {
        Console.WriteLine("--- Cifrul Vigenere (Substitutie Polialfabetica n=3) ---");

        string plaintext = "ABBBCCAB"; // Din exemplul tau: (ABB)(BCC)(AB)
        Console.WriteLine($"Plaintext:  {plaintext}");

        // 1. Criptare
        string ciphertext = Cripteaza(plaintext);
        Console.WriteLine($"Ciphertext: {ciphertext}"); // Ar trebui sa fie FWIRZTFW

        // 2. Decriptare
        string decrypted = Decripteaza(ciphertext);
        Console.WriteLine($"Decriptat:  {decrypted}");

        // 3. Criptanaliza (Explicatie)
        CriptanalizaExplicatie();

        Console.ReadKey();
    }

    static string Cripteaza(string text)
    {
        StringBuilder rez = new StringBuilder();
        int n = AlfabeteSubstitutie.Length;

        for (int i = 0; i < text.Length; i++)
        {
            char c = char.ToUpper(text[i]);
            int indexInClar = AlfabetClar.IndexOf(c);

            if (indexInClar != -1)
            {
                // Selectam alfabetul (0, 1 sau 2) in functie de pozitia i
                int alfabetIndex = i % n;
                rez.Append(AlfabeteSubstitutie[alfabetIndex][indexInClar]);
            }
            else
            {
                rez.Append(c); // Pastram caracterele care nu sunt litere
            }
        }
        return rez.ToString();
    }

    static string Decripteaza(string text)
    {
        StringBuilder rez = new StringBuilder();
        int n = AlfabeteSubstitutie.Length;

        for (int i = 0; i < text.Length; i++)
        {
            char c = char.ToUpper(text[i]);
            int alfabetIndex = i % n;

            // Gasim pozitia literei in alfabetul de substitutie corespunzator
            int indexInSubstitutie = AlfabeteSubstitutie[alfabetIndex].IndexOf(c);

            if (indexInSubstitutie != -
