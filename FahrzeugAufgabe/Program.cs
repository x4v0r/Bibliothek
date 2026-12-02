using FahrzeugAufgabe;

List<Fahrzeug> fahrzeuge = new List<Fahrzeug>();


Auto auto = new Auto("BMW" , 5);
Fahrrad fahrrad = new Fahrrad("Pegasus",26);
Cabrio cabrio = new Cabrio("Porsche", 2);


fahrzeuge.Add(fahrrad);
fahrzeuge.Add(cabrio);
fahrzeuge.Add(auto);

fahrrad.FahrradUmlackieren("Blau");
fahrrad.Hupen();
auto.Hupen();
cabrio.Hupen();

cabrio.VerdeckOeffnen();
fahrrad.Fahre(100);


foreach (var fahrzeug in fahrzeuge)
{
    
    Console.WriteLine(fahrzeug);
}