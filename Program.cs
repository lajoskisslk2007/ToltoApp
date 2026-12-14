using ToltoApp;

List<Toltoallomas> toltoallomas = new List<Toltoallomas>();
foreach (string sor in File.ReadAllLines("toltok.txt").Skip(1))
{
    string[] adatok = sor.Split('|');
    string Azonosito = adatok[0];
    string Varos = adatok[1];
    string Tipus = adatok[2];
    int TeljesitmenyKW = int.Parse(adatok[3]);
    int NapiToltesDb = int.Parse(adatok[4]);
    int ArFtKWh = int.Parse(adatok[5]);
    bool Uzemel = adatok[6] == "true";
    Toltoallomas Toltoallomas = new Toltoallomas(Azonosito, Varos, Tipus, TeljesitmenyKW, NapiToltesDb, ArFtKWh, Uzemel);
    toltoallomas.Add(Toltoallomas);
}
Console.WriteLine(toltoallomas.Count);
int aktivtolto = toltoallomas.Where(t => t.Uzemel = true && t.TeljesitmenyKW >= 150).Count();
Console.WriteLine(aktivtolto);
var toltotipus = toltoallomas.Select(t => t.Tipus).Distinct();
foreach (var item in toltoallomas.OrderByDescending(t => t.NapiToltesDb).Take(3))
{
    Console.WriteLine(item);
}

Console.WriteLine($"Egyedi toltoallomasok:{string.Join(",", toltotipus)}");
int osszes = toltoallomas.Select(t => t.NapiToltesDb).Sum();
Console.WriteLine(osszes);
Console.WriteLine($"Átlagos napi töltések: {toltoallomas.Average(t => t.NapiToltesDb):F1}");
int min = toltoallomas.Select(t => t.TeljesitmenyKW).Min();
int max = toltoallomas.Select(t => t.TeljesitmenyKW).Max();
Console.WriteLine(min);
Console.WriteLine(max);
int legdragabb=toltoallomas.Select(t =>  t.ArFtKWh).Max();
foreach (var item in toltoallomas)
{
    if(legdragabb== item.ArFtKWh)
    {
        Console.WriteLine(item.Azonosito + " " + item.Varos +" "+ item.ArFtKWh);
    }
}
int legolcsobb = toltoallomas.Select(t => t.ArFtKWh).Min();
foreach (var item in toltoallomas)
{
    if (legolcsobb == item.ArFtKWh)
    {
        Console.WriteLine(item.Azonosito + " " + item.Varos + " " + item.ArFtKWh);
    }
}
var létezik=toltoallomas.Exists(t => t.Azonosito=="CH-107");
if (létezik)
{
    Console.WriteLine("CH - 107 azonosítójú töltő: " + toltoallomas.Find(t => t.Azonosito == "CH-107").Varos +"("+toltoallomas.Find(t => t.Azonosito == "CH-107").Tipus +" "+ toltoallomas.Find(t => t.Azonosito == "CH-107").TeljesitmenyKW +" KW)");
}
else
{
    Console.WriteLine("Nincs CH-107 típusú töltőállomás");
}
var valami = toltoallomas.FirstOrDefault(t => t.Uzemel == false && t.Tipus == "[HPC]");
Console.WriteLine(valami);
if (valami == null)
{
    Console.WriteLine("Nincs HPC típusú töltőállomás");
}