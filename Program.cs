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
Console.WriteLine($"Egyedi toltoallomasok:{string.Join(",", toltotipus)}");
int osszes = toltoallomas.Select(t => t.NapiToltesDb).Sum();
Console.WriteLine(osszes);
int min = toltoallomas.Select(t => t.TeljesitmenyKW).Min();
int max = toltoallomas.Select(t => t.TeljesitmenyKW).Max();
Console.WriteLine(min);
Console.WriteLine(max);