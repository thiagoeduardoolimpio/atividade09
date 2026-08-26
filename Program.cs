using System;
class Program
{
    static void Main()
    {
        Console.Write("Digite a fita de DNA: ");
        string dna = Console.ReadLine();

        string complementar = "";

        for (int i = 0; i < dna.Length; i++)
        {
            char baseDNA = dna[i];

            if (baseDNA >= 'a' && baseDNA <= 'z')
            {
                baseDNA = (char)(baseDNA - 32);
            }
            
            switch (baseDNA)
            {
                case 'A':
                    complementar += 'T';
                    break;
                case 'T':
                    complementar += 'A';
                    break;
                case 'C':
                    complementar += 'G';
                    break;
                case 'G':
                    complementar += 'C';
                    break;
                default:
                    Console.WriteLine("DNA invalido");
                    return;
            }
        }
        Console.WriteLine("Fita complementar: " + complementar);
    }
}