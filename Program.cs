using System;

namespace delegatesAndEvents
{
    public delegate void RaceWinnerHandler(int winner);

    public class Race
    {
        public event RaceWinnerHandler OnRaceComplete;

        public void Racing(int contestants, int laps)
        {
            Console.WriteLine("Ready\nSet\nGo!");
            Random r = new Random();
            int[] participants = new int[contestants];
            bool done = false;
            int champ = -1;

            while (!done)
            {
                for (int i = 0; i < contestants; i++)
                {
                    if (participants[i] <= laps)
                    {
                        participants[i] += r.Next(1, 5);
                    }
                    else
                    {
                        champ = i;
                        done = true;
                        break;
                    }
                }
            }

            OnRaceComplete?.Invoke(champ);
        }
    }

    class Program
    {
        public static void Main()
        {
            Race round1 = new Race();

            round1.OnRaceComplete += footRace;
            Console.WriteLine("Foot race:");
            round1.Racing(5, 20); 

            Console.WriteLine();

            round1.OnRaceComplete += carRace;
            Console.WriteLine("Car race:");
            round1.Racing(5, 20);

            Console.WriteLine();

            round1.OnRaceComplete += winner =>
            {
                Console.WriteLine($"Bike number {winner} crossed the finish line first!");
            };
            Console.WriteLine("Bike race:");
            round1.Racing(5, 20);
        }
        public static void carRace(int winner)
        {
            Console.WriteLine($"Car number {winner} is the winner.");
        }

        public static void footRace(int winner)
        {
            Console.WriteLine($"Racer number {winner} is the winner.");
        }
    }
}