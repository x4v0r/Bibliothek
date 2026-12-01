using SpielfigurAufgabe;

class Program
{
    static void Main(string[] args)
    {
        var ritter = new Spielfigur("Ritter", 100);
        ritter.Leben -= 30;
        Console.WriteLine(ritter.Status);
        ritter.Leben = 500;
        Console.WriteLine(ritter.Status);
        ritter.NimmSchaden(120);
        Console.WriteLine(ritter.Status);
        Console.WriteLine($"Besiegt? {ritter.IstBesiegt}");
        ritter.Heilen(40);
        Console.WriteLine(ritter.Status);
    }
}

