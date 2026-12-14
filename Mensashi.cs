
string artikelname;
decimal einzelpreis;
int menge;

decimal zwischentotal;
decimal rabattProzent;
decimal rabattbetrag;
decimal endtotal;

// Eingaben
Console.WriteLine("Artikelname eingeben:");
artikelname = Console.ReadLine();

Console.WriteLine("Einzelpreis eingeben:");
einzelpreis = decimal.Parse(Console.ReadLine());

// Menge überprüfen und erneut abfragen
do
{
    Console.WriteLine("Menge eingeben:");
    menge = int.Parse(Console.ReadLine());

    if (menge < 1)
    {
        Console.WriteLine("Fehler: Ungültige Menge! Bitte mindestens 1 eingeben.");
    }

} while (menge < 1);

// Zwischentotal berechnen
zwischentotal = einzelpreis * menge;

// Rabatt bestimmen
if (menge >= 5)
{
    rabattProzent = 20;
}
else if (menge >= 3)
{
    rabattProzent = 10;
}
else
{
    rabattProzent = 0;
}

// Rabattbetrag und Endtotal berechnen
rabattbetrag = zwischentotal * rabattProzent / 100;
endtotal = zwischentotal - rabattbetrag;

// Kassenbeleg ausgeben
Console.WriteLine("----- Kassenbeleg -----");
Console.WriteLine("Artikel: " + artikelname);
Console.WriteLine("Einzelpreis: CHF " + einzelpreis.ToString("F2"));
Console.WriteLine("Menge: " + menge);
Console.WriteLine("Zwischentotal: CHF " + zwischentotal.ToString("F2"));
Console.WriteLine("Rabatt: " + rabattProzent + "%");
Console.WriteLine("Rabattbetrag: CHF " + rabattbetrag.ToString("F2"));
Console.WriteLine("Endtotal: CHF " + endtotal.ToString("F2"));

// Etiketten für jede Einheit erstellen
Console.WriteLine("------------------------");
Console.WriteLine("Etiketten:");

for (int i = 1; i <= menge; i++)
{
    Console.WriteLine("Etikette Nummer " + i + ": " + artikelname);
}
