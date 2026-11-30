class Lager
{
    public List<Artikel> ArtikelListe = new List<Artikel>();

    
    public decimal GesamtWert
    {
        get
        {
            decimal lagerWert = 0m;
            foreach (var artikel in ArtikelListe)
            {
                lagerWert += artikel.Bestand*artikel.Preis;
            }
            return lagerWert;
        }
    }

    public int Gesamtbestand
    {
        get
        {
            int gesamtAnzahl = 0;
            foreach (var artikel in ArtikelListe)
            {
                gesamtAnzahl += artikel.Bestand;
            }
            return gesamtAnzahl;
        }
    }


    private Artikel FindeArtikel(string name)
    {
        foreach (var artikel in ArtikelListe)
        {
            if (artikel.Name == name)
            {
                return artikel;
            }
        }
        return null;
    }
    
    public void Anlegen(Artikel neuerArtikel)
    {
        if (neuerArtikel is null)
        {
            throw new ArgumentException("Artikel darf nicht null sein!");
        }
        
        Artikel gefundenerArtikel = FindeArtikel(neuerArtikel.Name);
        if (gefundenerArtikel != null)
        {
            gefundenerArtikel.BestandErhoehen(neuerArtikel.Bestand);
        }
        ArtikelListe.Add(neuerArtikel);
    }

    public void Verkaufen(string Name, int Anzahl)
    {
        foreach (var artikel in ArtikelListe)
        {
            if (ArtikelListe.Contains(artikel))
            {
                artikel.Bestand -= Anzahl;
            }

            if (artikel.Bestand < Anzahl)
            {
                throw new ArgumentException("Bestand nicht ausreichend!");
            }

            if (Anzahl < 1)
            {
                throw new ArgumentException("Verkaufsmenge darf nicht unter 1 liegen!");
            }
            
            artikel.Bestand -= Anzahl;
        }
    }
}