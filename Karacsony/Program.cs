using Karacsony;

List<Ajandek> ajandekok = new List<Ajandek>();

if (File.Exists("ajandekok.txt"))
{
    foreach (string sor in File.ReadAllLines("ajandekok.txt"))
    {
        if (!string.IsNullOrWhiteSpace(sor))
        {
            Ajandek ajandek = new Ajandek(sor);
            ajandekok.Add(ajandek);
            Console.WriteLine(ajandek);
        }
    }
}
Console.WriteLine("Raktárstatisztika \n");
int osszAj = ajandekok.Sum(j => j.KeszletDb);
double atlagAr = ajandekok.Average(j => j.Egysegar);
int legolcsobb = ajandekok.Min(j => j.Egysegar);
int legtobb = ajandekok.Max(j => j.KeszletDb);
int jatekdb = ajandekok.Count(j => j.Kategoria == "Játék");
bool vanHusz = ajandekok.Any(j => j.Egysegar > 20000);

Console.WriteLine($"Összes ajándék a raktárban: {osszAj} db");
Console.WriteLine($"Átlagos egységár: {atlagAr} Ft");
Console.WriteLine($"Legolcsóbb ajándék ára: {legolcsobb} Ft");
Console.WriteLine($"Legnagyobb készletmennyiség: {legtobb} db");
Console.WriteLine($"Játék kategóriájú termékek száma: {jatekdb} db");
Console.WriteLine($"Van 20 000 Ft feletti ajándék? {(vanHusz ? "Igen" : "Nem")}");


Console.WriteLine("\n Add meg a keresett ajándék kategóriát:");
string keresettKategoria = Console.ReadLine();

bool talalat = false;
foreach (var ajandek in ajandekok)
{
    if (ajandek.KategoriaEgyezik(keresettKategoria))
    {
        Console.WriteLine($"{ajandek}");
        talalat = true;
    }
}
if (!talalat)
{
    Console.WriteLine("Nem található ilyen kategória.");
}

List<Ajandek> bosegesKeszlet = ajandekok.Where(j => j.KeszletDb >= 60).ToList();
File.WriteAllLines("boseges_keszlet.txt", bosegesKeszlet.Select(j => j.ToString()));
Console.WriteLine($"\nSikeresen elmentve {bosegesKeszlet.Count} db legalább 60 darabos készletű ajándék a boseges_keszlet.txt' fájlba.");