int minWalkPerDay = int.Parse(Console.ReadLine());
int howManyWalksPerDay = int.Parse(Console.ReadLine());
int caloriesOfTheCatPerDay = int.Parse(Console.ReadLine());

if (minWalkPerDay < 1 || minWalkPerDay > 50)
{
    Console.WriteLine("Invalid minutes walk per day.");
    return;
}

if (howManyWalksPerDay < 1 || howManyWalksPerDay > 10)
{
    Console.WriteLine("Invalid number of walks per day.");
    return;
}

if (caloriesOfTheCatPerDay < 100 || caloriesOfTheCatPerDay > 4000)
{
    Console.WriteLine("Invalid calories per day.");
    return;
}

int totalMinWalkPerDay = minWalkPerDay * howManyWalksPerDay;
int totalBurnedCaloriesPerDay = totalMinWalkPerDay * 5;
double halfCaloriesPerDay = caloriesOfTheCatPerDay / 2;

if (totalBurnedCaloriesPerDay >= halfCaloriesPerDay)
{
    Console.WriteLine($"Yes, the walk for your cat is enough. Burned calories per day: {totalBurnedCaloriesPerDay}.");
}
else
{
    Console.WriteLine($"No, the walk for your cat is not enough. Burned calories per day: {totalBurnedCaloriesPerDay}."
);
}