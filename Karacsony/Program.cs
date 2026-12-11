using Karacsony;

List<Ajandek> ajandekok = new List<Ajandek>();

if (File.Exists("ajandek.txt"))
{
    foreach (string sor in File.ReadAllLines("ajandek.txt"))
    {
        if (!string.IsNullOrWhiteSpace(sor))
        {
            Ajandek ajandek = new Ajandek(sor);
            ajandekok.Add(ajandek);
            Console.WriteLine(ajandek);
        }
    }
}