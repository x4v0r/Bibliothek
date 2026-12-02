namespace G05_Formen;

public abstract class Form
{
    public abstract Form Skaliere(double faktor);

    public abstract double Flaeche();

    public abstract double Umfang();

    public string Beschreibung()
    {
        return $"Umfang: {Umfang():F2}, Fläche : {Flaeche():F2}";
    }
}