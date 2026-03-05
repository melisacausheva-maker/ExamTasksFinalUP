string tournamentName;
int totalGames = 0;
int totalWins = 0;
int totalLosses = 0;

while ((tournamentName = Console.ReadLine()) != "End of tournaments")
{
    int numberOfGames = int.Parse(Console.ReadLine());

    if (numberOfGames < 1 || numberOfGames > 15)
    {
        Console.WriteLine("Invalid number of games.");
        return;
    }

    for (int game = 1; game < numberOfGames; game++)
    {
        int desisPoints = int.Parse(Console.ReadLine());
        int opponentPoints = int.Parse(Console.ReadLine());

        if (desisPoints < 0 || desisPoints > 150)
        {
            Console.WriteLine("Invalid points.");
            return;
        }
        if (opponentPoints < 0 || opponentPoints > 150)
        {
            Console.WriteLine("Invalid points.");
            return;
        }

        int diff = desisPoints - opponentPoints;
        totalGames++;

        if (desisPoints > opponentPoints)
        {
            totalWins++;
         //   Console.WriteLine($"Game {game} of tournament {tournamentName}: win with {diff} points.");
        }
        else
        {
            totalLosses++;
          //  Console.WriteLine($"Game {game} of tournament {tournamentName}: lost with {diff} points.");
        }
    }
}

double winPercent = totalWins * 100.0 / totalGames;
double lossPercent = totalLosses * 100.0 / totalGames;

Console.WriteLine($"{winPercent:F2}% matches win");
Console.WriteLine($"{lossPercent:F2}% matches lost");
