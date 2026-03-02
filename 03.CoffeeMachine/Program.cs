string drink = Console.ReadLine();
string sugar = Console.ReadLine();
int numOfDrinks = int.Parse(Console.ReadLine());

if (drink != "Espresso" && drink != "Cappuccino" && drink != "Tea")
{
    Console.WriteLine("Invalid choice of drink.");
    return;
}

if (sugar != "Without" && sugar != "Normal" && sugar != "Extra")
{
    Console.WriteLine("Invalid choice for sugar.");
    return;
}

if (numOfDrinks < 1 || numOfDrinks > 50)
{
    Console.WriteLine("Invalid number of drinks.");
    return;
}

double pricePerCup = 0;

if (drink == "Espresso")
{
    if (sugar == "Without")
    {
        pricePerCup = 0.90;
    }
    else if (sugar == "Normal")
    {
        pricePerCup = 1.00;
    }
    else if (sugar == "Extra")
    {
        pricePerCup = 1.20;
    }
}
else if (drink == "Cappuccino")
{
    if (sugar == "Without")
    {
        pricePerCup = 1.00;
    }
    else if (sugar == "Normal")
    {
        pricePerCup = 1.20;
    }
    else if (sugar == "Extra")
    {
        pricePerCup = 1.60;
    }
}
else if (drink == "Tea")
{
    if (sugar == "Without")
    {
        pricePerCup = 0.50;
    }
    else if (sugar == "Normal")
    {
        pricePerCup = 0.60;
    }
    else if (sugar == "Extra")
    {
        pricePerCup = 0.70;
    }
}

double total = pricePerCup * numOfDrinks;

if (sugar == "Without")
{
    total *= 0.65;
}

if (drink == "Espresso" && numOfDrinks >= 5)
{
    total *= 0.75;
}

if (total > 15)
{
    total *= 0.80;
}

Console.WriteLine($"You bought {numOfDrinks} cups of {drink} for {total:F2} lv.");
