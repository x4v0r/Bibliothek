using FahrzeugAufgabe;

List<Fahrzeug> fahrzeuge = new List<Fahrzeug>();


Auto auto = new Auto("BMW" , 5);
Fahrrad fahrrad = new Fahrrad("Pegasus",26);
Cabrio cabrio = new Cabrio("Porsche", 2);


fahrzeuge.Add(fahrrad);
fahrzeuge.Add(cabrio);
fahrzeuge.Add(auto);

fahrrad.Fahre(100);


foreach (var fahrzeug in fahrzeuge)
{
    //Typ prüfen
    if (fahrzeug is Cabrio cab)
    {
        cab.VerdeckOeffnen();
    }
    Console.WriteLine(fahrzeug);
    fahrzeug.Hupen();
    Console.WriteLine();
}