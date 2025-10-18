using System.Globalization;

internal class Program
{
    private static void Main(string[] args)
    {
        // Console.WriteLine("Hello, World!");
        // Console.WriteLine("Hello, Mariusz!");
        // Console.WriteLine($"Mariusz jest {args[0]}");
        int liczba=int.Parse(args[0]);
        Console.WriteLine($"Sumą 2+{liczba} jest {2 + liczba}");
    }
}