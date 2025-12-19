using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using SnakeGame.Enums;
using SnakeGame.Services;

namespace SnakeGame.Views
{
    /// <summary>
    /// Главное окно игры.
    /// Отвечает за отображение игрового поля и обработку пользовательского ввода.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Игровой сервис.
        /// </summary>
        private readonly GameService _gameService;
        
        /// <summary>
        /// Размер одной клетки в пикселях.
        /// </summary>
        private double _cellSize;
        
        /// <summary>
        /// Таймер для обновления времени на экране.
        /// </summary>
        private readonly DispatcherTimer _uiTimer;
        
        /// <summary>
        /// Конструктор главного окна.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            
            _gameService = new GameService();
            _gameService.GameUpdated += OnGameUpdated;
            _gameService.RedrawRequired += OnRedrawRequired;
            _gameService.GameOver += OnGameOver;
            
            // Таймер для обновления UI (время)
            _uiTimer = new DispatcherTimer();
            _uiTimer.Interval = TimeSpan.FromMilliseconds(100);
            _uiTimer.Tick += (s, e) => UpdateTimeDisplay();
            
            UpdateOverlay(GameState.Menu);
        }
        
        /// <summary>
        /// Обработчик изменения размера канваса.
        /// </summary>
        private void GameCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            CalculateCellSize();
            DrawGame();
        }
        
        /// <summary>
        /// Смещение поля по X для центрирования.
        /// </summary>
        private double _offsetX;
        
        /// <summary>
        /// Смещение поля по Y для центрирования.
        /// </summary>
        private double _offsetY;
        
        /// <summary>
        /// Вычисляет размер клетки на основе размера канваса.
        /// Динамически подстраивает размер поля под окно.
        /// </summary>
        private void CalculateCellSize()
        {
            if (GameCanvas.ActualWidth <= 0 || GameCanvas.ActualHeight <= 0)
                return;
            
            // Фиксированный размер клетки для хорошего вида
            _cellSize = 35;
            
            // Вычисляем сколько клеток поместится
            int newWidth = Math.Max(12, (int)(GameCanvas.ActualWidth / _cellSize));
            int newHeight = Math.Max(12, (int)(GameCanvas.ActualHeight / _cellSize));
            
            // Обновляем размер поля только если игра не активна
            if (_gameService.State == GameState.Menu || _gameService.State == GameState.GameOver)
            {
                if (_gameService.Board.Width != newWidth || _gameService.Board.Height != newHeight)
                {
                    _gameService.SetBoardSize(newWidth, newHeight);
                }
            }
            
            // Центрируем поле (небольшие отступы по краям)
            double fieldWidth = _cellSize * _gameService.Board.Width;
            double fieldHeight = _cellSize * _gameService.Board.Height;
            _offsetX = (GameCanvas.ActualWidth - fieldWidth) / 2;
            _offsetY = (GameCanvas.ActualHeight - fieldHeight) / 2;
        }
        
        /// <summary>
        /// Отрисовывает игровое поле.
        /// </summary>
        private void DrawGame()
        {
            GameCanvas.Children.Clear();
            
            if (_cellSize <= 0)
                return;
            
            // Рисуем сетку (опционально)
            DrawGrid();
            
            // Рисуем всю еду
            foreach (var food in _gameService.FoodItems)
            {
                DrawFood(food);
            }
            
            // Рисуем змейку
            DrawSnake();
        }
        
        /// <summary>
        /// Рисует сетку игрового поля.
        /// </summary>
        private void DrawGrid()
        {
            var gridBrush = new SolidColorBrush(Color.FromArgb(30, 255, 255, 255));
            var borderBrush = new SolidColorBrush(Color.FromRgb(74, 124, 35)); // Зелёная рамка
            
            double fieldWidth = _cellSize * _gameService.Board.Width;
            double fieldHeight = _cellSize * _gameService.Board.Height;
            
            // Рисуем фон игрового поля
            var background = new Rectangle
            {
                Width = fieldWidth,
                Height = fieldHeight,
                Fill = new SolidColorBrush(Color.FromRgb(20, 30, 50))
            };
            Canvas.SetLeft(background, _offsetX);
            Canvas.SetTop(background, _offsetY);
            GameCanvas.Children.Add(background);
            
            // Рисуем сетку
            for (int x = 0; x <= _gameService.Board.Width; x++)
            {
                var line = new Line
                {
                    X1 = _offsetX + x * _cellSize,
                    Y1 = _offsetY,
                    X2 = _offsetX + x * _cellSize,
                    Y2 = _offsetY + fieldHeight,
                    Stroke = gridBrush,
                    StrokeThickness = 0.5
                };
                GameCanvas.Children.Add(line);
            }
            
            for (int y = 0; y <= _gameService.Board.Height; y++)
            {
                var line = new Line
                {
                    X1 = _offsetX,
                    Y1 = _offsetY + y * _cellSize,
                    X2 = _offsetX + fieldWidth,
                    Y2 = _offsetY + y * _cellSize,
                    Stroke = gridBrush,
                    StrokeThickness = 0.5
                };
                GameCanvas.Children.Add(line);
            }
            
            // Рисуем рамку вокруг игрового поля
            var border = new Rectangle
            {
                Width = fieldWidth,
                Height = fieldHeight,
                Stroke = borderBrush,
                StrokeThickness = 3,
                Fill = Brushes.Transparent
            };
            Canvas.SetLeft(border, _offsetX);
            Canvas.SetTop(border, _offsetY);
            GameCanvas.Children.Add(border);
        }
        
        /// <summary>
        /// Рисует змейку.
        /// </summary>
        private void DrawSnake()
        {
            var snake = _gameService.Snake;
            
            for (int i = 0; i < snake.Body.Count; i++)
            {
                var segment = snake.Body[i];
                bool isHead = i == 0;
                
                var rect = new Rectangle
                {
                    Width = _cellSize - 2,
                    Height = _cellSize - 2,
                    Fill = isHead ? snake.Color : snake.BodyColor,
                    RadiusX = isHead ? _cellSize / 4 : _cellSize / 6,
                    RadiusY = isHead ? _cellSize / 4 : _cellSize / 6
                };
                
                Canvas.SetLeft(rect, _offsetX + segment.X * _cellSize + 1);
                Canvas.SetTop(rect, _offsetY + segment.Y * _cellSize + 1);
                GameCanvas.Children.Add(rect);
                
                // Рисуем глаза на голове
                if (isHead)
                {
                    DrawSnakeEyes(segment);
                }
            }
        }
        
        /// <summary>
        /// Рисует глаза змейки.
        /// </summary>
        private void DrawSnakeEyes(Models.Position headPos)
        {
            var direction = _gameService.Snake.CurrentDirection;
            double eyeSize = _cellSize / 5;
            double eyeOffset = _cellSize / 4;
            
            double baseX = _offsetX + headPos.X * _cellSize + _cellSize / 2;
            double baseY = _offsetY + headPos.Y * _cellSize + _cellSize / 2;
            
            double eye1X, eye1Y, eye2X, eye2Y;
            
            switch (direction)
            {
                case Direction.Up:
                    eye1X = baseX - eyeOffset;
                    eye1Y = baseY - eyeOffset;
                    eye2X = baseX + eyeOffset;
                    eye2Y = baseY - eyeOffset;
                    break;
                case Direction.Down:
                    eye1X = baseX - eyeOffset;
                    eye1Y = baseY + eyeOffset;
                    eye2X = baseX + eyeOffset;
                    eye2Y = baseY + eyeOffset;
                    break;
                case Direction.Left:
                    eye1X = baseX - eyeOffset;
                    eye1Y = baseY - eyeOffset;
                    eye2X = baseX - eyeOffset;
                    eye2Y = baseY + eyeOffset;
                    break;
                case Direction.Right:
                default:
                    eye1X = baseX + eyeOffset;
                    eye1Y = baseY - eyeOffset;
                    eye2X = baseX + eyeOffset;
                    eye2Y = baseY + eyeOffset;
                    break;
            }
            
            var eye1 = new Ellipse
            {
                Width = eyeSize,
                Height = eyeSize,
                Fill = Brushes.White
            };
            Canvas.SetLeft(eye1, eye1X - eyeSize / 2);
            Canvas.SetTop(eye1, eye1Y - eyeSize / 2);
            GameCanvas.Children.Add(eye1);
            
            var eye2 = new Ellipse
            {
                Width = eyeSize,
                Height = eyeSize,
                Fill = Brushes.White
            };
            Canvas.SetLeft(eye2, eye2X - eyeSize / 2);
            Canvas.SetTop(eye2, eye2Y - eyeSize / 2);
            GameCanvas.Children.Add(eye2);
            
            // Зрачки
            double pupilSize = eyeSize / 2;
            var pupil1 = new Ellipse
            {
                Width = pupilSize,
                Height = pupilSize,
                Fill = Brushes.Black
            };
            Canvas.SetLeft(pupil1, eye1X - pupilSize / 2);
            Canvas.SetTop(pupil1, eye1Y - pupilSize / 2);
            GameCanvas.Children.Add(pupil1);
            
            var pupil2 = new Ellipse
            {
                Width = pupilSize,
                Height = pupilSize,
                Fill = Brushes.Black
            };
            Canvas.SetLeft(pupil2, eye2X - pupilSize / 2);
            Canvas.SetTop(pupil2, eye2Y - pupilSize / 2);
            GameCanvas.Children.Add(pupil2);
        }
        
        /// <summary>
        /// Рисует еду.
        /// </summary>
        private void DrawFood(Models.Food food)
        {
            var ellipse = new Ellipse
            {
                Width = _cellSize - 4,
                Height = _cellSize - 4,
                Fill = food.Color
            };
            
            // Добавляем эффект свечения для особой еды
            if (food.FoodType != FoodType.Apple)
            {
                ellipse.Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    Color = ((SolidColorBrush)food.Color).Color,
                    BlurRadius = 10,
                    ShadowDepth = 0,
                    Opacity = 0.8
                };
            }
            
            Canvas.SetLeft(ellipse, _offsetX + food.Position.X * _cellSize + 2);
            Canvas.SetTop(ellipse, _offsetY + food.Position.Y * _cellSize + 2);
            GameCanvas.Children.Add(ellipse);
        }
        
        /// <summary>
        /// Обработчик нажатия клавиш.
        /// </summary>
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Up:
                case Key.W:
                    _gameService.SetDirection(Direction.Up);
                    break;
                case Key.Down:
                case Key.S:
                    _gameService.SetDirection(Direction.Down);
                    break;
                case Key.Left:
                case Key.A:
                    _gameService.SetDirection(Direction.Left);
                    break;
                case Key.Right:
                case Key.D:
                    _gameService.SetDirection(Direction.Right);
                    break;
                case Key.Space:
                    if (_gameService.State == GameState.Playing || _gameService.State == GameState.Paused)
                    {
                        _gameService.TogglePause();
                    }
                    break;
                case Key.Enter:
                    if (_gameService.State == GameState.Menu || _gameService.State == GameState.GameOver)
                    {
                        StartGame();
                    }
                    break;
                case Key.Escape:
                    if (_gameService.State == GameState.Playing)
                    {
                        _gameService.TogglePause();
                    }
                    break;
            }
        }
        
        /// <summary>
        /// Запускает игру.
        /// </summary>
        private void StartGame()
        {
            NameInputPanel.Visibility = Visibility.Collapsed;
            OverlayStartButton.Visibility = Visibility.Visible;
            
            // Пересчитываем размер поля перед стартом
            CalculateCellSize();
            
            _gameService.StartNewGame();
            _uiTimer.Start();
            
            StartButton.Content = "🔄 ЗАНОВО";
            PauseButton.IsEnabled = true;
            SpeedSlider.IsEnabled = false;
            ClassicModeRadio.IsEnabled = false;
            ExtendedModeRadio.IsEnabled = false;
        }
        
        /// <summary>
        /// Обработчик кнопки Старт.
        /// </summary>
        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            StartGame();
        }
        
        /// <summary>
        /// Обработчик кнопки Пауза.
        /// </summary>
        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            _gameService.TogglePause();
        }
        
        /// <summary>
        /// Обработчик кнопки Рекорды.
        /// </summary>
        private void HighScoresButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new HighScoresWindow(_gameService.HighScoreService);
            dialog.Owner = this;
            dialog.ShowDialog();
        }
        
        /// <summary>
        /// Обработчик изменения скорости.
        /// </summary>
        private void SpeedSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (SpeedLabel != null)
            {
                int speed = (int)e.NewValue;
                SpeedLabel.Text = speed.ToString();
                _gameService?.SetSpeed(speed);
            }
        }
        
        /// <summary>
        /// Обработчик выбора режима игры.
        /// </summary>
        private void GameModeRadio_Checked(object sender, RoutedEventArgs e)
        {
            if (_gameService != null && ClassicModeRadio != null)
            {
                var mode = ClassicModeRadio.IsChecked == true ? GameMode.Classic : GameMode.Extended;
                _gameService.SetGameMode(mode);
            }
        }
        
        /// <summary>
        /// Обработчик сохранения результата.
        /// </summary>
        private void SaveScoreButton_Click(object sender, RoutedEventArgs e)
        {
            string playerName = PlayerNameInput.Text.Trim();
            if (string.IsNullOrEmpty(playerName))
            {
                playerName = "Игрок";
            }
            
            _gameService.AddHighScore(playerName);
            
            NameInputPanel.Visibility = Visibility.Collapsed;
            OverlayMessage.Text = $"Результат сохранён!\n\nНажмите СТАРТ для новой игры";
            OverlayStartButton.Visibility = Visibility.Visible;
        }
        
        /// <summary>
        /// Обработчик события обновления игры.
        /// </summary>
        private void OnGameUpdated(object? sender, GameUpdateEventArgs e)
        {
            ScoreText.Text = e.Score.ToString();
            LengthText.Text = e.SnakeLength.ToString();
            
            UpdateOverlay(e.State);
            UpdatePauseButton(e.State);
        }
        
        /// <summary>
        /// Обработчик события перерисовки.
        /// </summary>
        private void OnRedrawRequired(object? sender, EventArgs e)
        {
            DrawGame();
        }
        
        /// <summary>
        /// Обработчик события окончания игры.
        /// </summary>
        private void OnGameOver(object? sender, int score)
        {
            _uiTimer.Stop();
            
            StartButton.Content = "▶ СТАРТ";
            PauseButton.IsEnabled = false;
            SpeedSlider.IsEnabled = true;
            ClassicModeRadio.IsEnabled = true;
            ExtendedModeRadio.IsEnabled = true;
            
            bool isHighScore = _gameService.HighScoreService.IsHighScore(score);
            
            if (isHighScore)
            {
                OverlayTitle.Text = "🎉 НОВЫЙ РЕКОРД!";
                OverlayMessage.Text = $"Счёт: {score}\nДлина: {_gameService.Snake.Length}";
                NameInputPanel.Visibility = Visibility.Visible;
                OverlayStartButton.Visibility = Visibility.Collapsed;
                PlayerNameInput.Focus();
                PlayerNameInput.SelectAll();
            }
            else
            {
                OverlayTitle.Text = "💀 ИГРА ОКОНЧЕНА";
                OverlayMessage.Text = $"Счёт: {score}\nДлина: {_gameService.Snake.Length}\n\nНажмите СТАРТ для новой игры";
            }
        }
        
        /// <summary>
        /// Обновляет отображение времени.
        /// </summary>
        private void UpdateTimeDisplay()
        {
            int seconds = _gameService.GameTimeSeconds;
            int minutes = seconds / 60;
            seconds %= 60;
            TimeText.Text = $"{minutes}:{seconds:D2}";
        }
        
        /// <summary>
        /// Обновляет состояние оверлея.
        /// </summary>
        private void UpdateOverlay(GameState state)
        {
            switch (state)
            {
                case GameState.Menu:
                    OverlayPanel.Visibility = Visibility.Visible;
                    OverlayTitle.Text = "🐍 ЗМЕЙКА";
                    OverlayMessage.Text = "Нажмите СТАРТ для начала игры";
                    OverlayStartButton.Visibility = Visibility.Visible;
                    NameInputPanel.Visibility = Visibility.Collapsed;
                    break;
                    
                case GameState.Playing:
                    OverlayPanel.Visibility = Visibility.Collapsed;
                    break;
                    
                case GameState.Paused:
                    OverlayPanel.Visibility = Visibility.Visible;
                    OverlayTitle.Text = "⏸ ПАУЗА";
                    OverlayMessage.Text = "Нажмите ПРОБЕЛ для продолжения";
                    OverlayStartButton.Visibility = Visibility.Collapsed;
                    NameInputPanel.Visibility = Visibility.Collapsed;
                    break;
                    
                case GameState.GameOver:
                    OverlayPanel.Visibility = Visibility.Visible;
                    break;
            }
        }
        
        /// <summary>
        /// Обновляет текст кнопки паузы.
        /// </summary>
        private void UpdatePauseButton(GameState state)
        {
            PauseButton.Content = state == GameState.Paused ? "▶ ПРОДОЛЖИТЬ" : "⏸ ПАУЗА";
        }
        
        /// <summary>
        /// Обработчик закрытия окна.
        /// </summary>
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            _gameService.StopGame();
            _uiTimer.Stop();
        }
    }
}
