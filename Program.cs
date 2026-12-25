using System;
using System.Text;

namespace GameRatingSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            GameAccount player1 = new StandardAccount("Василь", 120);
            GameAccount player2 = new HalfLossAccount("Богдан", 100);
            GameAccount player3 = new WinStreakAccount("Андрій", 100);

            Console.WriteLine("Симуляція ігор розпочалась\n");

            PlayMatch(player1, player2, GameFactory.CreateStandardGame(30));
            PlayMatch(player3, player1, GameFactory.CreateStandardGame(20));
            PlayMatch(player3, player1, GameFactory.CreateOnePlayerRatingGame(40, player3.UserName));
            PlayMatch(player2, player1, GameFactory.CreateTrainingGame());

            player1.GetStats();
            player2.GetStats();
            player3.GetStats();

            Console.WriteLine("\nПеревірка некоректних даних:");

            try
            {
                Console.WriteLine("\nСпроба провести гру з від'ємним рейтингом");
                player1.WinGame(player2.UserName, GameFactory.CreateStandardGame(-10));
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine(ex.Message);
            }

        }

        static void PlayMatch(GameAccount winner, GameAccount loser, BaseGame game)
        {
            winner.WinGame(loser.UserName, game);
            loser.LoseGame(winner.UserName, game);

            Console.WriteLine($"Гра #{game.GameId} ({game.GameType}): {winner.UserName} переміг {loser.UserName}.");
        }
    }
}
