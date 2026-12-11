using Karacsonyi;

List<Ajandek> ajandekok = new List<Ajandek>();
Console.WriteLine("Karácsonyi ajándéknyilvántartó");
if (File.Exists("ajandekok.txt"))
{
    foreach (string sor in File.ReadAllLines("ajandekok.txt"))
    {
        if (string.IsNullOrWhiteSpace(sor))
        {
            continue;
        }
        else
        {
            Ajandek aktajandek = new Ajandek(sor);
            ajandekok.Add(aktajandek);
            Console.WriteLine(aktajandek);
        }
    }
}
else
{
    Console.WriteLine("A 'jaratok.txt' fájl nem található");
}

Console.WriteLine("\nRaktárstatisztikák");

//4.
int db = ajandekok.Sum(a => a.KeszletDb);
Console.WriteLine($"Összes ajándék a raktárban: {db} db");

//5.
double atlag = ajandekok.Average(a => a.Egysegar);
Console.WriteLine($"Átlagos egységár: {atlag:N0} Ft");

//6.
int olcso = ajandekok.Min(a => a.Egysegar);
Console.WriteLine($"Legolcsóbb ajándék ára: {olcso} Ft");

//7.
int legnagyobb = ajandekok.Max(a => a.KeszletDb);
Console.WriteLine($"Legnagyobb készletmennyiség: {legnagyobb} db");

//8.
int db2 = ajandekok.Count(a => a.Kategoria == "Játék");
Console.WriteLine($"Játék kategóriájú termékek száma: {db2} db");

//9.
bool tobbmint = ajandekok.Any(a => a.Egysegar > 20000);
Console.WriteLine($"Van 20 000 Ft feletti ajándék? {(tobbmint ? "Igen" : "Nem")}");

Console.WriteLine("\nKategória kereső");

Console.Write("Add meg a keresett ajándék kategóriát: ");
string kategoriakeres = Console.ReadLine();

bool talalat = false;
foreach (Ajandek a in ajandekok)
{
    if (a.KategoriaEgyezik(kategoriakeres))
    {
        talalat = true;
        Console.WriteLine($"- [{a.Kod}] {a.Megnevezes} -> Teljes készletérték: {a.KeszletErtek():N0} Ft");
    }
}
if (!talalat)
{
    Console.WriteLine("Nincs ilyen kategória!");
}

List<string> ujtxt = new List<string>();

foreach (Ajandek a in ajandekok)
{
    if( a.KeszletDb >= 60)
    {
        ujtxt.Add(a.ToString());
    }
}

File.WriteAllLines("boseges_keszlet.txt", ujtxt);
Console.WriteLine($"Sikeresen elmentve {ujtxt.Count} db legalább 60 darabos készletű ajándék a 'boseges_keszlet.txt' fájlba.");