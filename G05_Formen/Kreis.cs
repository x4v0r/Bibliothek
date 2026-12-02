namespace G05_Formen;

public class Kreis : Form
{
    public double Radius
    {
        get;
        private set
        {
            if (value <=0)
            {
                throw new ArgumentException("Radius muss größer 0 sein!");
            }
            field = value;
        }
    }

    public override double Umfang()
    {
        return (2*Math.PI) *Radius;
    }

    public override double Flaeche()
    {
        return Math.PI * Math.Pow(Radius, 2);
    }

    public override Form Skaliere(double faktor)
    {
        return new Kreis(Radius * faktor);
    }
    
    public override string ToString()
    {
        return $"Kreis {Radius}: Fläche {Flaeche():F2}, Umfang {Umfang():F2}";
    }

    public Kreis(double radius)
    {
        Radius = radius;
    }
}