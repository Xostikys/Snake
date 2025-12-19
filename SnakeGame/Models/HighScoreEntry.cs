using System;

namespace SnakeGame.Models
{
    /// <summary>
    /// Модель записи в таблице рекордов.
    /// </summary>
    public class HighScoreEntry
    {
        /// <summary>
        /// Имя игрока.
        /// </summary>
        public string PlayerName { get; set; }
        
        /// <summary>
        /// Набранные очки.
        /// </summary>
        public int Score { get; set; }
        
        /// <summary>
        /// Длина змейки в конце игры.
        /// </summary>
        public int SnakeLength { get; set; }
        
        /// <summary>
        /// Дата и время игры.
        /// </summary>
        public DateTime Date { get; set; }
        
        /// <summary>
        /// Продолжительность игры в секундах.
        /// </summary>
        public int DurationSeconds { get; set; }
        
        /// <summary>
        /// Создаёт новую запись рекорда.
        /// </summary>
        public HighScoreEntry()
        {
            PlayerName = "Игрок";
            Score = 0;
            SnakeLength = 3;
            Date = DateTime.Now;
            DurationSeconds = 0;
        }
        
        /// <summary>
        /// Создаёт новую запись рекорда с указанными параметрами.
        /// </summary>
        public HighScoreEntry(string playerName, int score, int snakeLength, int durationSeconds)
        {
            PlayerName = playerName;
            Score = score;
            SnakeLength = snakeLength;
            Date = DateTime.Now;
            DurationSeconds = durationSeconds;
        }
        
        /// <summary>
        /// Возвращает форматированную продолжительность.
        /// </summary>
        public string GetFormattedDuration()
        {
            TimeSpan ts = TimeSpan.FromSeconds(DurationSeconds);
            return ts.TotalHours >= 1 
                ? $"{(int)ts.TotalHours}:{ts.Minutes:D2}:{ts.Seconds:D2}"
                : $"{ts.Minutes}:{ts.Seconds:D2}";
        }
        
        /// <summary>
        /// Возвращает форматированную дату.
        /// </summary>
        public string GetFormattedDate()
        {
            return Date.ToString("dd.MM.yy HH:mm");
        }
    }
}
