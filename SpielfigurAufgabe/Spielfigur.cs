namespace SpielfigurAufgabe;


public class Spielfigur
{
    
    public string Name { get; }
    public int MaxLeben { get; }
    private int _leben;

    public int Leben
    {
        get
        {
            return _leben;
        }
        
        set
        {
            if (value > MaxLeben)
            {
                _leben = MaxLeben;
            }
            
            else  if (value < 0)
            {
                _leben = 0;
            }

            else
            {
                _leben = value;
            }
        }
    }

    public bool IstBesiegt
    {
        get
        {
            if (Leben <= 0)
            {
                return true;
            }

            return false;
        }
    }

    public string Status
    {
        get { return $"{Name}: {Leben} / {MaxLeben}"; }
    }

    public void NimmSchaden(int punkte)
    {
        if (punkte < 0)
        {
            throw new ArgumentOutOfRangeException("Wert muss positiv sein!");
        }

        Leben -= punkte;
    }
    
    public void Heilen(int punkte)
    {
        if (punkte < 0)
        {
            throw new ArgumentOutOfRangeException("Wert muss positiv sein!");
        }
        
        if (IstBesiegt)
        {
            return;
        }

        Leben += punkte;
    }

    
    //Konstruktor
    public Spielfigur(string name, int maxLeben)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentException("Name muss ausgefüllt sein!");
        }
        Name = name.Trim();
        MaxLeben = maxLeben;
        Leben = MaxLeben;
    }
}



/*
public class Spielfigur
{
    private string _name;
    private int _maxLeben = 100;
    private int _leben;
    
    public Spielfigur(string name, int maxLeben)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name muss ausgefüllt sein!");
        }

        if (maxLeben <= 0)
        {
            throw new ArgumentOutOfRangeException("Max Leben muss positiv sein!");
        }
        
        _name = name;
        _maxLeben = maxLeben;
        _leben = _maxLeben;
    }

    public string GetName()
    {
        return _name;
    }

    public int GetMaxLeben()
    {
        return _maxLeben;
    }
    
    public int GetLeben()
    {
        return _leben;
    }
    
    public void SetLeben(int value)
    {
        if (value < 0)
        {
            _leben = 0;
        }

        else if (value > _maxLeben)
        {
            _leben = _maxLeben;
        }
        else
        {
            _leben = value;
        }
        
        // _leben = Math.Clamp(value, 0, _maxLeben) - Alternative schreibwese - Selbe Funktion
        // Parameterreihenfolge: Value, Minimum, Maximum
    }
}
*/