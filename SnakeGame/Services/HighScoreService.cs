using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using SnakeGame.Models;

namespace SnakeGame.Services
{
    /// <summary>
    /// Сервис для управления таблицей рекордов.
    /// Обеспечивает сохранение и загрузку рекордов из файла.
    /// </summary>
    public class HighScoreService
    {
        /// <summary>
        /// Путь к файлу с рекордами.
        /// </summary>
        private readonly string _filePath;
        
        /// <summary>
        /// Максимальное количество записей в таблице.
        /// </summary>
        private const int MaxEntries = 10;
        
        /// <summary>
        /// Список рекордов.
        /// </summary>
        public List<HighScoreEntry> HighScores { get; private set; }
        
        /// <summary>
        /// Создаёт новый сервис рекордов.
        /// </summary>
        public HighScoreService()
        {
            // Сохраняем в папку пользователя
            string appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SnakeGame");
            
            Directory.CreateDirectory(appDataPath);
            _filePath = Path.Combine(appDataPath, "highscores.json");
            
            HighScores = new List<HighScoreEntry>();
            LoadHighScores();
        }
        
        /// <summary>
        /// Загружает рекорды из файла.
        /// </summary>
        public void LoadHighScores()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    string json = File.ReadAllText(_filePath);
                    var loaded = JsonSerializer.Deserialize<List<HighScoreEntry>>(json);
                    if (loaded != null)
                    {
                        HighScores = loaded.OrderByDescending(e => e.Score).Take(MaxEntries).ToList();
                    }
                }
            }
            catch (Exception)
            {
                // В случае ошибки начинаем с пустого списка
                HighScores = new List<HighScoreEntry>();
            }
        }
        
        /// <summary>
        /// Сохраняет рекорды в файл.
        /// </summary>
        public void SaveHighScores()
        {
            try
            {
                var options = new JsonSerializerOptions 
                { 
                    WriteIndented = true 
                };
                string json = JsonSerializer.Serialize(HighScores, options);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception)
            {
                // Игнорируем ошибки сохранения
            }
        }
        
        /// <summary>
        /// Добавляет новую запись в таблицу рекордов.
        /// </summary>
        /// <param name="entry">Запись для добавления</param>
        /// <returns>True, если запись попала в топ-10</returns>
        public bool AddEntry(HighScoreEntry entry)
        {
            // Проверяем, достоин ли результат попадания в таблицу
            if (!IsHighScore(entry.Score))
                return false;
            
            HighScores.Add(entry);
            HighScores = HighScores.OrderByDescending(e => e.Score).Take(MaxEntries).ToList();
            SaveHighScores();
            
            return true;
        }
        
        /// <summary>
        /// Проверяет, является ли результат рекордом (попадает в топ-10).
        /// </summary>
        /// <param name="score">Проверяемый результат</param>
        /// <returns>True, если результат попадает в таблицу</returns>
        public bool IsHighScore(int score)
        {
            if (HighScores.Count < MaxEntries)
                return score > 0;
            
            return score > HighScores.Min(e => e.Score);
        }
        
        /// <summary>
        /// Возвращает позицию результата в таблице (1-based).
        /// </summary>
        /// <param name="score">Результат</param>
        /// <returns>Позиция или -1, если не попадает в таблицу</returns>
        public int GetRank(int score)
        {
            if (!IsHighScore(score))
                return -1;
            
            int rank = 1;
            foreach (var entry in HighScores.OrderByDescending(e => e.Score))
            {
                if (score > entry.Score)
                    return rank;
                rank++;
            }
            
            return Math.Min(rank, MaxEntries);
        }
        
        /// <summary>
        /// Очищает таблицу рекордов.
        /// </summary>
        public void ClearHighScores()
        {
            HighScores.Clear();
            SaveHighScores();
        }
        
        /// <summary>
        /// Возвращает лучший результат.
        /// </summary>
        public int GetBestScore()
        {
            return HighScores.Count > 0 ? HighScores.Max(e => e.Score) : 0;
        }
    }
}
