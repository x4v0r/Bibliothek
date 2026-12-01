using WarenkorbAufgabe;
Console.OutputEncoding = System.Text.Encoding.UTF8;
var kaffee = new Artikel("Kaffee 500g", 6.49m);
var tasse = new Artikel("Tasse", 8.90m);
var filter = new Artikel("Filtertüten", 1.99m);

var korb = new Warenkorb();
korb.Hinzufuegen(kaffee, 2);
korb.Hinzufuegen(tasse, 1);
korb.Hinzufuegen(filter, 3);
korb.Hinzufuegen(kaffee, 1);
Console.WriteLine(korb.Beleg());

korb.MengeAendern("Filtertüten", 1);
korb.Entfernen("Tasse");
kaffee.Preis = 5.99m;
Console.WriteLine(korb.Beleg());

var gutschein = new Gutschein("WINTER10", 10);
Console.WriteLine($"Gutschein angenommen? {korb.GutscheinEinloesen(gutschein)}");
Console.WriteLine($"Zweiter Gutschein angenommen? {korb.GutscheinEinloesen(new Gutschein("NOCHMAL", 50))}");
Console.WriteLine(korb.Beleg());
try
{
    korb.Hinzufuegen(tasse, 0);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Fehler: {ex.Message}");
}

// Erwartete Ausgabe

//  3 x Kaffee 500 g 6,49 € 19,47 €
//  1 x Tasse 8,90 € 8,90 €
//  3 x Filtertüten 1,99 € 5,97 €
// Zwischensumme 34,34 €
// Gesamt (7 Artikel) 34,34 €

//  3 x Kaffee 500 g 5,99 € 17,97 €
//  1 x Filtertüten 1,99 € 1,99 €
// Zwischensumme 19,96 €
// Gesamt (4 Artikel) 19,96 €

// Gutschein angenommen? True
// Zweiter Gutschein angenommen? False
//  3 x Kaffee 500 g 5,99 € 17,97 €
//  1 x Filtertüten 1,99 € 1,99 €
// Zwischensumme 19,96 €
// Gutschein WINTER10 -2,00 €
// Gesamt (4 Artikel) 17,96 €

// Fehler: Die Menge muss zwischen 1 und 99 liegen.