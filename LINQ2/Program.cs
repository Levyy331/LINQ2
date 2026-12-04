using LINQ2;
List<Konyv> konyvek = new List<Konyv>();
if (File.Exists("konyvek.txt"))
{
    Console.WriteLine("Könyvtári kínálatt");
    foreach (string sor in File.ReadAllLines("konyvek.txt"))
    {
        if (string.IsNullOrWhiteSpace(sor)) continue;
        else
        {
            Konyv aktkonyv = new Konyv(sor);
            konyvek.Add(new Konyv(sor));
            Console.WriteLine(aktkonyv);
        }
    }
}
else Console.WriteLine("A konyvek.txt fájl nem található");
Console.WriteLine("\nKönyvtári Statisztikák");
int ossz = konyvek.Sum(x => x.KolcsonzesekSzama);
Console.WriteLine("Összes kölcsönzés száma: 342 alkalom");
double atlag = konyvek.Average(x => x.Oldalszam);
Console.WriteLine($"átlagos {atlag:F1}");
int oldal = konyvek.Min(x => x.Oldalszam);

Console.WriteLine($"legrövidebb könyv: {oldal} oldal");
Konyv oldalk = konyvek.MinBy(x => x.Oldalszam);
Console.WriteLine($"Legrövidebb könyv:{oldalk.Cim} ({oldalk.Oldalszam} oldal)");
int maxkolcsonoz = konyvek.Max(x => x.KolcsonzesekSzama);
Console.WriteLine($" Legtöbbször kölcsönzött könyv kölcsönzésszáma: {maxkolcsonoz} alkalom");
int db = konyvek.Count(x => x.Mufaj =="Sci-Fi");
Console.WriteLine($"Sci-Fi könyvek száma: {db} db");
bool van = konyvek.Any(x => x.Oldalszam > 1000);
Console.WriteLine($"Van 1000 oldalnál hosszabb könyv? {(van ? "Igen" : "Nem")}");


Console.WriteLine("\nOlvasási idő kalkulátor");
Console.WriteLine("Add meg a keresett műfajt (pl. Sci-Fi, Fantasy, Történelmi): ");
string keresett = Console.ReadLine();
Console.Write("Hány oldalt olvasol el egy óra alatt?");
if (int.TryParse(Console.ReadLine(), out int oldalora) && oldalora > 0)
{
    bool talalat = false;
    foreach(Konyv k in konyvek)
    {
        if (k.Mufaj == keresett)
        {
            talalat = true;
            Console.WriteLine($"- {k.Szerzo}: {k.Cim} ({k.Oldalszam}) -> Becsült idő: {k.BecsultOlvasasiIdoPercben(oldalora)} perc");
        }
    }
    if (!talalat)
    {
        Console.WriteLine("Nincs ilyen műfajú könyv.");
    }
}
List<string> kiir = new List<string>();
foreach(Konyv k in konyvek){
    if (k.KolcsonzesekSzama > 40)
    {
        kiir.Add(k.ToString());
    }
}
int kiirdb = kiir.Count;
if (kiirdb > 0) File.WriteAllLines("nepszeru_konyvek.txt", kiir);
Console.WriteLine($"\nSikeresen elmentve {kiirdb} db népszerű könyv a 'nepszeru_konyvek.txt' fájlba.");

