Random rnd = new Random();
int wynik = rnd.Next(0, 2);
string rezultat = wynik == 0 ? "orzeł" : "reszka";
Console.WriteLine(rezultat);