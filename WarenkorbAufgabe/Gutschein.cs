namespace WarenkorbAufgabe;

public class Gutschein
{
    public string Code { get; }
    public int Prozent { get; }
    
    //Konstruktor
    public Gutschein(string code, int prozent)
    {
        if (string.IsNullOrEmpty(code))
        {
            throw new ArgumentException("Code ist ungültig!");
        }

        if (prozent < 1 || prozent > 100)
        {
            throw new ArgumentException("Ungültiger Rabattwert!");
        }
        Code = code;
        Prozent = prozent;
        
    }
}