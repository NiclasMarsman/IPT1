// Eingabe
Console.WriteLine("Name des Produkts:");
string name = Console.ReadLine();

int amount;

do
{
    Console.WriteLine("Wie viele " + name + " willst du kaufen?");
    amount = int.Parse(Console.ReadLine());

    if (amount < 1)
    {
        Console.WriteLine("Ungültige Menge. Bitte erneut eingeben.");
    }
}
while (amount < 1);

Console.WriteLine("Wie teuer ist ein(e) " + name + "?");
double price = double.Parse(Console.ReadLine());

// Verarbeitung
double completePrice = amount * price;
double discount = 0;

// Rabatt
if (amount >= 5)
{
    discount = 0.20;
}
else if (amount >= 3)
{
    discount = 0.10;
}

double discountAmount = Math.Round(completePrice * discount, 2);
double finalPrice = Math.Round(completePrice - discountAmount, 2);

// Ausgabe
Console.WriteLine("Produkt: " + name);
Console.WriteLine("Menge: " + amount);
Console.WriteLine("Zwischenbetrag: " + completePrice + " CHF");
Console.WriteLine("Rabatt: " + discount * 100 + "%");
Console.WriteLine("Rabattbetrag: " + discountAmount + " CHF");
Console.WriteLine("Endpreis: " + finalPrice + " CHF");

// Etiketten
for (int i = 1; i <= amount; i++)
{
    Console.WriteLine("Etikett " + i + ": " + name);
}

-----------------------------------------------------------------------------------------------------------

## LS10
