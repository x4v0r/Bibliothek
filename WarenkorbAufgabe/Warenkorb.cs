namespace WarenkorbAufgabe;

using System.Text;
 
public class Warenkorb
{
    private List<Position> _positions = new List<Position>();

    private Gutschein _gutschein = null;
    // Ist der Artikel schon im Korb, wird die Menge erhöht - keine zweite Position
    public void Hinzufuegen(Artikel artikel, int menge)
    {
        if (artikel == null)
        {
            throw new ArgumentException("Artikel darf nicht null sein!");
        }
        
        if (menge < 1 || menge > 99)
        {
            throw new ArgumentException("Menge muss zwischen 1 und 99 liegen!");
        }
        
        var gefundenePosition = Finde(artikel.Name);

        if (gefundenePosition != null)
        {
            gefundenePosition.Menge += menge;
        }
        else
        {
            _positions.Add(new Position(artikel, menge));
        }
    }

    // false, wenn der Artikel nicht im Korb ist
    public bool MengeAendern(string name, int menge)
    {
        var gefundenerArtikel = Finde(name);

        if (gefundenerArtikel != null)
        {
            gefundenerArtikel.Menge = menge;
            return true;
        }

        return false;
    }

    // false, wenn der Artikel nicht im Korb ist
    public bool Entfernen(string name)
    {
        var gefundenerArtikel = Finde(name);

        if (gefundenerArtikel != null)
        {
            _positions.Remove(gefundenerArtikel);
            return true;
        }
        return false;
    }

    // nur ein Gutschein pro Warenkorb
    public bool GutscheinEinloesen(Gutschein gutschein)
    {
        if (gutschein == null)
        {
            throw new ArgumentException("Gutschein darf nicht null sein!");
        }
        
        if (_gutschein == null)
        {
            _gutschein = gutschein;
            return true;
        }
       return false;
    }

    private Position? Finde(string name)
    {
        
        foreach (var position in _positions)
        {
            if (position.Artikel.Name == name)
            {
                return position;
            }
        }
        return null;
    }

    // siehe Ausgabe
    public string Beleg()
    {
        StringBuilder sb = new StringBuilder();
        foreach (var position in _positions)
        {
            sb.AppendLine($"{position.Menge,2}x {position.Artikel.Name,-12} {position.Artikel.Preis,8:C} {position.Summe,10:C}");
        }
        sb.AppendLine($"Zwischensumme: {Zwischensumme,21:C}");
        if (_gutschein != null)
        {
            string gutscheinLabel = $"Gutschein {_gutschein.Code}";
            sb.AppendLine($"{gutscheinLabel,-28} {-Rabatt,7:C}");
        }
        sb.AppendLine($"Gesamt ({AnzahlArtikel} Artikel) {Gesamt,17:C}");
        return sb.ToString();
    }
    
    public int AnzahlArtikel
    {
        get
        {
            int ArtikelAnzahl = 0;
            foreach (var position in _positions)
            {
              ArtikelAnzahl += position.Menge;
            }
            return ArtikelAnzahl;
        }
    }
    
    public decimal Zwischensumme
    {
        get
        {
            decimal Summe = 0;
            foreach (var position in _positions)
            {
                Summe += position.Summe;
            }
            return Summe;
        }
    }

    public decimal Gesamt
    {
        get
        {
            return Zwischensumme - Rabatt;
        }
        
    }

    public decimal Rabatt
    {
        get
        {
            if (_gutschein == null)
            {
                return 0m;
            }
            return Math.Round(Zwischensumme * _gutschein.Prozent / 100m, 2);
        }
    }
}