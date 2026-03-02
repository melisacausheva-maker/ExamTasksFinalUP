double budget = double.Parse(Console.ReadLine());
string actor;
//bool budgetFlag = false;
double payment = 0;

if (budget < 1000.0 || budget > 2100000.0)
{
    Console.WriteLine("Invalid budget.");
    return;
}

while ((actor = Console.ReadLine()) != "ACTION")
{
    if (actor.Length > 15)
    {
        payment = budget * 0.20;
    }
    else
    {
        payment = double.Parse(Console.ReadLine());
    }

    budget -= payment;

    if (budget < 0)
    {
      //  budgetFlag = true;
        Console.WriteLine($"We need {Math.Abs(budget):F2} leva for our actors.");
        break;
    }
}

if (budget>0)
{
    Console.WriteLine($"We are left with {budget:F2} leva.");
}

//if (!budgetFlag)
//{
  //  Console.WriteLine($"We are left with {budget:F2} leva.");
//}
