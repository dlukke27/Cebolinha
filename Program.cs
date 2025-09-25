Console.Clear();
Console.WriteLine("Escreva a frase");
string frase = Console.ReadLine();
string cebolinha = frase.Replace("r", "l").Replace("R", "L");
Console.Clear();
Console.WriteLine($"\nO Cebolinha diz: {cebolinha}");

