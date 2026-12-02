using G05_Formen;

List<Form> formen = new List<Form>();
formen.Add(new Rechteck(4, 2.5));
formen.Add(new Rechteck(3, 3));
formen.Add(new Rechteck(0.5, 12));
formen.Add(new Kreis(1));
formen.Add(new Kreis(28));

foreach (Form item in formen)
{
    item.Beschreibung();
    Console.WriteLine($"{item}");
    Form itemSkaliert = item.Skaliere(2);
    Console.WriteLine($"{itemSkaliert}");
}
