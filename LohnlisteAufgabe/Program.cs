namespace LohnlisteAufgabe;

class Program
{
    static void Main(string[] args)
    {
    Console.OutputEncoding = System.Text.Encoding.UTF8;   
        
    var belegschaft = new List<Mitarbeiter>
    {
        new Angestellter("Kim", 3850m),
        new Stundenkraft("Sam", 18.50m, 64),
        new Azubi("Jo", 2),
        new Angestellter("Mika", 4200m),
        new Werkstudent("Lena", 16m, 70),
        new Praktikant("Tom"),
    };
    decimal summe = 0;
    foreach (var m in belegschaft)
    {
        Console.WriteLine(m);
        summe += m.Monatslohn();
    }
    Console.WriteLine(new string('-', 40));
    Console.WriteLine($"{"Summe",-26}{summe,14:C}");
    try
    {
        new Werkstudent("Ben", 16m, 90);
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Fehler: {ex.Message}");
    }

    }
}

