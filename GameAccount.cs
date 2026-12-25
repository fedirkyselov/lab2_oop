using System;
using System.Collections.Generic;

namespace GameRatingSystem
{
    public abstract class GameAccount
    {
        public string UserName { get; }
        private readonly List<GameRecord> _gameHistory = new List<GameRecord>();
        private int _currentRating;

        public int CurrentRating
        {
            get => _currentRating;
            private set
            {
                if (value < 1)
                    _currentRating = 1;
                else
                    _currentRating = value;
            }
        }

        public int GamesCount => _gameHistory.Count;

        public abstract string AccountType { get; }

        protected GameAccount(string userName, int initialRating = 100)
        {
            if (string.IsNullOrWhiteSpace(userName))
                throw new ArgumentException("Ім'я користувача не може бути порожнім.");

            if (initialRating < 1)
                throw new ArgumentOutOfRangeException(nameof(initialRating), "Початковий рейтинг не може бути менше 1.");

            UserName = userName;
            CurrentRating = initialRating;
        }

        protected abstract int CalculateWinPoints(int gameRating);
        protected abstract int CalculateLosePoints(int gameRating);

        public void WinGame(string opponentName, BaseGame game)
        {
            int gameRating = game.GetRating(UserName);
            int points = CalculateWinPoints(gameRating);

            CurrentRating += points;
            _gameHistory.Add(new GameRecord(game.GameId, opponentName, game.GameType, GameResult.Win, points));
        }

        public void LoseGame(string opponentName, BaseGame game)
        {
            int gameRating = game.GetRating(UserName);
            int points = CalculateLosePoints(gameRating);

            int oldRating = CurrentRating;
            CurrentRating -= points;

            int realChange = CurrentRating - oldRating;

            _gameHistory.Add(new GameRecord(game.GameId, opponentName, game.GameType, GameResult.Loss, realChange));
        }

        public void GetStats()
        {
            Console.WriteLine($"\nСтатистика гравця {UserName} ({AccountType}), Рейтинг: {CurrentRating}, Зіграно ігор: {GamesCount}");
            Console.WriteLine("----------------------------------------------------------------------");
            Console.WriteLine($"{"ID Гри",-6} | {"Опонент",-10} | {"Тип гри",-16} | {"Результат",-10} | {"Зміна",-6}");
            Console.WriteLine("----------------------------------------------------------------------");

            if (_gameHistory.Count == 0)
                Console.WriteLine("0 ігор зіграно");
            else
                foreach (var record in _gameHistory)
                {
                    string status = record.Result == GameResult.Win ? "Перемога" : "Поразка";
                    string change = record.RatingChange > 0 ? "+" + record.RatingChange : record.RatingChange.ToString();
                    Console.WriteLine($"{record.GameId,-6} | {record.OpponentName,-10} | {record.GameType,-16} | {status,-10} | {change,-6}");
                }
        }
    }

    public class StandardAccount : GameAccount
    {
        public StandardAccount(string userName, int initialRating = 100) : base(userName, initialRating)
        {
        }

        public override string AccountType => "Стандартний";

        protected override int CalculateWinPoints(int gameRating)
        {
            return gameRating;
        }

        protected override int CalculateLosePoints(int gameRating)
        {
            return gameRating;
        }
    }

    public class HalfLossAccount : GameAccount
    {
        public HalfLossAccount(string userName, int initialRating = 100) : base(userName, initialRating)
        {
        }

        public override string AccountType => "Половина при програші";

        protected override int CalculateWinPoints(int gameRating)
        {
            return gameRating;
        }

        protected override int CalculateLosePoints(int gameRating)
        {
            return gameRating / 2;
        }
    }

    public class WinStreakAccount : GameAccount
    {
        private const int StreakBonus = 10;
        private int _winStreak = 0;

        public WinStreakAccount(string userName, int initialRating = 100) : base(userName, initialRating)
        {
        }

        public override string AccountType => "Бонус за серію";

        protected override int CalculateWinPoints(int gameRating)
        {
            if (gameRating == 0)
                return 0;

            _winStreak++;

            if (_winStreak >= 2)
                return gameRating + StreakBonus * (_winStreak - 1);
            else
                return gameRating;
        }

        protected override int CalculateLosePoints(int gameRating)
        {
            if (gameRating == 0)
                return 0;

            _winStreak = 0;
            return gameRating;
        }
    }

    public class GameRecord
    {
        public int GameId { get; }
        public string OpponentName { get; }
        public string GameType { get; }
        public GameResult Result { get; }
        public int RatingChange { get; }

        public GameRecord(int gameId, string opponentName, string gameType, GameResult result, int ratingChange)
        {
            GameId = gameId;
            OpponentName = opponentName;
            GameType = gameType;
            Result = result;
            RatingChange = ratingChange;
        }
    }
}
