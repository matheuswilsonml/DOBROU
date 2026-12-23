using UnityEngine;

namespace Dobrou
{
    /// <summary>Estado que atravessa as cenas: pontuacao e vidas.</summary>
    public static class GameSession
    {
        public static int Score { get; private set; }
        public static int Lives { get; private set; } = 3;
        public static int Coins { get; private set; }

        public static void ResetGame()
        {
            Score = 0;
            Lives = 3;
            Coins = 0;
        }

        public static void AddScore(int amount)
        {
            Score = Mathf.Max(0, Score + amount);
        }

        public static void AddCoin()
        {
            Coins++;
            AddScore(50);
            if (Coins % 20 == 0)
                AddLife();
        }

        public static void AddLife()
        {
            Lives = Mathf.Min(5, Lives + 1);
        }

        /// <returns>True se ainda restam vidas.</returns>
        public static bool LoseLife()
        {
            Lives--;
            return Lives > 0;
        }
    }
}
