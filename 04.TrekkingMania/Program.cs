int howManyGroupsOfClimbers = int.Parse(Console.ReadLine());
//int peopleIngroup = int.Parse(Console.ReadLine());

if (howManyGroupsOfClimbers < 1 || howManyGroupsOfClimbers > 1000)
{
    Console.WriteLine("Invalid number of groups.");
    return;
}
/*
if (peopleIngroup < 1 || peopleIngroup > 1000)
{
    Console.WriteLine("Invalid number of person in group.");
    return;
}*/

int musala = 0;
int monblan = 0;
int kilimanjaro = 0;
int k2 = 0;
int everest = 0;

int peopleInGroup = 0;

for (int i = 0; i < howManyGroupsOfClimbers; i++)
{
    int people = int.Parse(Console.ReadLine());

    if (people < 1 || people > 1000)
    {
        Console.WriteLine("Invalid number of person in group.");
        return;
    }
    peopleInGroup += people;

    if (people <= 5)
    {
        musala += people;
    }
    else if (people <= 12)
    {
        monblan += people;
    }
    else if (people <= 25)
    {
        kilimanjaro += people;
    }
    else if (people <= 40)
    {
        k2 += people;
    }
    else
    {
        everest += people;
    }
}

Console.WriteLine($"{(musala * 100.0 / peopleInGroup):F2}%");
Console.WriteLine($"{(monblan * 100.0 / peopleInGroup):F2}%");
Console.WriteLine($"{(kilimanjaro * 100.0 / peopleInGroup):F2}%");
Console.WriteLine($"{(k2 * 100.0 / peopleInGroup):F2}%");
Console.WriteLine($"{(everest * 100.0 / peopleInGroup):F2}%");

