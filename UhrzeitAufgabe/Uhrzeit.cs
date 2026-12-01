namespace Uhrzeit;

public class Uhrzeit
{
    
    public int Stunde { get; }
    public int Minute { get; }
    public int MinutenSeitMitternacht
    {
        get
        {
            return (Stunde * 60) + Minute;
        }
    }
    public string AlsText()
    {
        return $"{Stunde:D2}:{Minute:D2}";
    }
    public Uhrzeit PlusMinuten(int minuten)
    {
        int MinutenGesamt = MinutenSeitMitternacht + minuten;
        int normalisiert = (MinutenGesamt + 1440) % 1440;
        return new Uhrzeit(normalisiert/60, normalisiert % 60);
    }
    public bool IstVor(Uhrzeit andere)
    {
       return MinutenSeitMitternacht < andere.MinutenSeitMitternacht;
    }

    public int MinutenBis(Uhrzeit spaeter)
    {
        if(spaeter.MinutenSeitMitternacht > MinutenSeitMitternacht)
        {
        return spaeter.MinutenSeitMitternacht -  MinutenSeitMitternacht;
        }
        else
        {
            return MinutenSeitMitternacht - spaeter.MinutenSeitMitternacht;
        }
        
    }
    
    
    //Konstruktor
    public Uhrzeit(int stunde, int minute)
    {
        if (stunde > 23 || stunde < 0)
        {
            throw new ArgumentException("Stunde muss zwischen 0 und 23 liegen!");
        }
        
        if (minute > 59 || minute < 0)
        {
            throw new ArgumentException("Ungültige Uhrzeit!");
        }
        
        Stunde = stunde;
        Minute = minute;
    }
}