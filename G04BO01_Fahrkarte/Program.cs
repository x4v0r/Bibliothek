using G04BO01_Fahrkarte;

var a = new Fahrkarte("Bonn-Köln", 30m, 3);
var b = a;
var c = new Fahrkarte("Bonn-Köln", 30m, 3);
a.Entwerten();
b.Entwerten();
c.Entwerten();
Console.WriteLine($"{a.Uebrig} {b.Uebrig} {c.Uebrig}");
Console.WriteLine(b.Entwerten());
Console.WriteLine(a.Entwerten());
Console.WriteLine($"{a.Entwertet} {a.Uebrig}");