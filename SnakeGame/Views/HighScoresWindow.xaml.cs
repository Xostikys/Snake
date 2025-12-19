using System.Collections.Generic;
using System.Linq;
using System.Windows;
using SnakeGame.Services;

namespace SnakeGame.Views
{
    /// <summary>
    /// Модель представления записи рекорда для DataGrid.
    /// </summary>
    public class HighScoreDisplayItem
    {
        public int Rank { get; set; }
        public string PlayerName { get; set; } = "";
        public int Score { get; set; }
        public int SnakeLength { get; set; }
        public string Duration { get; set; } = "";
        public string DateStr { get; set; } = "";
    }
    
    /// <summary>
    /// Окно таблицы рекордов.
    /// Отображает список лучших результатов.
    /// </summary>
    public partial class HighScoresWindow : Window
    {
        /// <summary>
        /// Сервис рекордов.
        /// </summary>
        private readonly HighScoreService _highScoreService;
        
        /// <summary>
        /// Конструктор окна рекордов.
        /// </summary>
        /// <param name="highScoreService">Сервис рекордов</param>
        public HighScoresWindow(HighScoreService highScoreService)
        {
            InitializeComponent();
            _highScoreService = highScoreService;
            LoadHighScores();
        }
        
        /// <summary>
        /// Загружает и отображает рекорды.
        /// </summary>
        private void LoadHighScores()
        {
            var items = new List<HighScoreDisplayItem>();
            int rank = 1;
            
            foreach (var entry in _highScoreService.HighScores.OrderByDescending(e => e.Score))
            {
                items.Add(new HighScoreDisplayItem
                {
                    Rank = rank++,
                    PlayerName = entry.PlayerName,
                    Score = entry.Score,
                    SnakeLength = entry.SnakeLength,
                    Duration = entry.GetFormattedDuration(),
                    DateStr = entry.GetFormattedDate()
                });
            }
            
            HighScoresGrid.ItemsSource = items;
            
            // Показываем сообщение, если таблица пуста
            EmptyMessage.Visibility = items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            HighScoresGrid.Visibility = items.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        }
        
        /// <summary>
        /// Обработчик кнопки очистки рекордов.
        /// </summary>
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Вы уверены, что хотите очистить таблицу рекордов?\nЭто действие нельзя отменить.",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
            
            if (result == MessageBoxResult.Yes)
            {
                _highScoreService.ClearHighScores();
                LoadHighScores();
            }
        }
        
        /// <summary>
        /// Обработчик кнопки закрытия.
        /// </summary>
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
