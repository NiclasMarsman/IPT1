// Eingabe
Console.WriteLine("Name des Produkts:");
string name = Console.ReadLine();

int amount;

do
{
    Console.WriteLine("Wie viel(e) " + name + "'s willst du kaufen?");
    string amountText = Console.ReadLine();
    amount = int.Parse(amountText);

    if (amount < 1)
    {
        Console.WriteLine("Ungültige Menge. Bitte erneut eingeben.");
    }
}
while (amount < 1);

Console.WriteLine("Wie teuer sind / ist ein(e) " + name + "?");
string priceText = Console.ReadLine();

// Verarbeitung
double price = double.Parse(priceText);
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

completePrice = completePrice * (1 - discount);
completePrice = Math.Round(completePrice, 2);

// Ausgabe
Console.WriteLine(amount + " " + name + " Preis: " + completePrice + " CHF");
Console.WriteLine("Rabatt: " + discount * 100 + "%");

// Etiketten
for (int i = 1; i <= amount; i++)
{
    Console.WriteLine("Etikett " + i + ": " + name);
}
