namespace Uhrzeit;

class Program
{
    static void Main(string[] args)
    {
        var start = new Uhrzeit(8, 5);
        var mittag = new Uhrzeit(12, 0);
        Console.WriteLine($"{start.AlsText()} ist Minute {start.MinutenSeitMitternacht} des Tages");
        Console.WriteLine($"{start.AlsText()} + 90 min = {start.PlusMinuten(90).AlsText()}");
        Console.WriteLine($"{start.AlsText()} - 30 min = {start.PlusMinuten(-30).AlsText()}");
        Console.WriteLine($"23:50 + 20 min = {new Uhrzeit(23, 50).PlusMinuten(20).AlsText()}");
        Console.WriteLine($"00:10 - 20 min = {new Uhrzeit(0, 10).PlusMinuten(-20).AlsText()}");
        Console.WriteLine($"{start.AlsText()} vor {mittag.AlsText()}? {start.IstVor(mittag)}");
        Console.WriteLine($"Minuten bis Mittag: {start.MinutenBis(mittag)}");
        Console.WriteLine($"start unverändert: {start.AlsText()}");

        try
        {
            new Uhrzeit(24, 0);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Fehler: {ex.Message}");
        }
        
    }
}
