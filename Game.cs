using System;

namespace GameRatingSystem
{
    public enum GameResult
    {
        Win,
        Loss
    }

    public abstract class BaseGame
    {
        private static int _nextID = 0;

        public int GameId { get; }

        protected int Rating { get; }

        public abstract string GameType { get; }

        protected BaseGame(int rating)
        {
            if (rating < 0)
                throw new ArgumentOutOfRangeException(nameof(rating), "Рейтинг на який грають не може бути від'ємним.");

            GameId = ++_nextID;
            Rating = rating;
        }

        public abstract int GetRating(string playerName);
    }

    public class StandardGame : BaseGame
    {
        public StandardGame(int rating) : base(rating)
        {
        }

        public override string GameType => "Стандартна";

        public override int GetRating(string playerName)
        {
            return Rating;
        }
    }

    public class TrainingGame : BaseGame
    {
        public TrainingGame() : base(0)
        {
        }

        public override string GameType => "Тренувальна";

        public override int GetRating(string playerName)
        {
            return 0;
        }
    }

    public class OnePlayerRatingGame : BaseGame
    {
        public string RatedPlayerName { get; }

        public OnePlayerRatingGame(int rating, string ratedPlayerName) : base(rating)
        {
            RatedPlayerName = ratedPlayerName;
        }

        public override string GameType => "Один на рейтинг";

        public override int GetRating(string playerName)
        {
            if (playerName == RatedPlayerName)
                return Rating;
            else
                return 0;
        }
    }

    public static class GameFactory
    {
        public static BaseGame CreateStandardGame(int rating)
        {
            BaseGame game = new StandardGame(rating);
            return game;
        }

        public static BaseGame CreateTrainingGame()
        {
            BaseGame game = new TrainingGame();
            return game;
        }

        public static BaseGame CreateOnePlayerRatingGame(int rating, string ratedPlayerName)
        {
            BaseGame game = new OnePlayerRatingGame(rating, ratedPlayerName);
            return game;
        }
    }
}
