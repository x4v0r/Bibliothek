namespace ThermostatAufgabe;

public class Thermostat
{
    public double Temperatur { get; private set; }
    public string Raum { get; }
    
    public double Minimum { get; } = 5.0;
    public double Maximum { get; } = 30.0;
    public double Standard { get; } = 20.0;
    public double Schrittweite { get; } = 0.5;

    public bool IstFrostschutz
    {
        get
        {
            if (Temperatur <= Minimum)
            {
                return true;
            }
            return false;
        }
        
    }

    public bool Einstellen(double temperatur)
    {
        if (temperatur < Minimum)
        {
            return false;
        }
        
        if (temperatur > Maximum)
        {
            return false;
        }
        
        Temperatur = temperatur;
        return true;
    }
    
    public bool Hoeher()
    {
        // return Einstellen(Temperatur + Schrittweite); - Alternative Schreibweise - greift auf die Methode Einstellen zu
        if (Temperatur >= Maximum)
        {
            return false;
        }
        Temperatur += Schrittweite;
        return true;
    }
    
    public bool Tiefer()
    {
        // return Einstellen(Temperatur - Schrittweite); - Alternative Schreibweise - greift auf die Methode Einstellen zu
        if (Temperatur <= Minimum)
        {
            return false;
        }
        Temperatur -= Schrittweite;
        return true;
    }

    public string Anzeige()
    {
        return $"{Raum}: {Temperatur:F1} °C";
    }
    
    //Konstruktor
    
    public Thermostat(string raum)
    {
        if (string.IsNullOrWhiteSpace(raum))
        {
            throw new ArgumentException("Raum darf nicht leer sein!");
        }
        
        Temperatur = Standard;
        Raum = raum.Trim();
    }
}