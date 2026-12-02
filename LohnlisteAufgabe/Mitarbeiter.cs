namespace LohnlisteAufgabe;

public abstract class Mitarbeiter
{
    public string Name { get; }
    public abstract string Art { get; }
    public abstract decimal Monatslohn();
    
    public override string ToString()
    {
        return $"{Name,-8} {Art,-19} {Monatslohn(),11:C}";
    }
    
    //Konstruktor
    public Mitarbeiter(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name muss ausgefüllt sein!");
        }
        Name = name;
    }
}

//Base-Klasse welche auf abstrakt gesetzt ist.
//Dient als theoretisches Konstrukt um dort die definierten Mitarbeiterobjekte zu sammeln.