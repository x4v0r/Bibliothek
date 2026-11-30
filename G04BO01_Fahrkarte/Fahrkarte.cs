namespace G04BO01_Fahrkarte;

class Fahrkarte
{
    private decimal _preis;
    private int _fahrten;
    public Fahrkarte(string strecke, decimal preis, int fahrten)
    {
        if (string.IsNullOrWhiteSpace(strecke))
        {
            throw new ArgumentException("Die Strecke fehlt.");
        }
        if (preis <= 0 || fahrten <= 0)
        {
            throw new ArgumentException("Preis und Fahrten müssen positiv sein.");
        }
        Strecke = strecke;
        _preis = preis;
        _fahrten = fahrten;
    }
    public string Strecke { get; }
    public string Inhaber { get; set; } = "";
    public int Fahrten
    {
        get { return _fahrten; }
    }
    public int Entwertet { get; private set; }
    public int Uebrig
    {
        get { return Fahrten - Entwertet; }
    }
    public bool Entwerten()
    {
        if (Uebrig == 0)
        {
            return false;
        }
        
        Entwertet++;
        return true;
    }
    private decimal PreisProFahrt()
    {
        return _preis / _fahrten;
    }
}
