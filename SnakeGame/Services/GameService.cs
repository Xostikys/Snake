using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Threading;
using SnakeGame.Enums;
using SnakeGame.Models;

namespace SnakeGame.Services
{
    /// <summary>
    /// Аргументы события обновления игры.
    /// </summary>
    public class GameUpdateEventArgs : EventArgs
    {
        public int Score { get; set; }
        public int SnakeLength { get; set; }
        public GameState State { get; set; }
        public string? Message { get; set; }
    }
    
    /// <summary>
    /// Главный игровой сервис.
    /// Управляет игровой логикой, таймером и состоянием игры.
    /// </summary>
    public class GameService
    {
        /// <summary>
        /// Игровое поле.
        /// </summary>
        public GameBoard Board { get; private set; }
        
        /// <summary>
        /// Змейка.
        /// </summary>
        public Snake Snake { get; private set; }
        
        /// <summary>
        /// Текущая еда на поле (список).
        /// </summary>
        public List<Food> FoodItems { get; private set; }
        
        /// <summary>
        /// Текущий режим игры.
        /// </summary>
        public GameMode CurrentMode { get; private set; }
        
        /// <summary>
        /// Количество еды в зависимости от режима.
        /// </summary>
        private int MaxFoodCount => CurrentMode == GameMode.Extended ? 3 : 1;
        
        /// <summary>
        /// Текущее состояние игры.
        /// </summary>
        public GameState State { get; private set; }
        
        /// <summary>
        /// Текущий счёт.
        /// </summary>
        public int Score { get; private set; }
        
        /// <summary>
        /// Время игры в секундах.
        /// </summary>
        public int GameTimeSeconds { get; private set; }
        
        /// <summary>
        /// Базовая скорость игры (интервал в мс).
        /// </summary>
        private int _baseSpeed = 150;
        
        /// <summary>
        /// Текущий множитель скорости.
        /// </summary>
        private double _speedMultiplier = 1.0;
        
        /// <summary>
        /// Время окончания эффекта скорости.
        /// </summary>
        private DateTime _speedEffectEndTime;
        
        /// <summary>
        /// Игровой таймер.
        /// </summary>
        private readonly DispatcherTimer _gameTimer;
        
        /// <summary>
        /// Таймер времени игры.
        /// </summary>
        private readonly DispatcherTimer _timeTimer;
        
        /// <summary>
        /// Сервис рекордов.
        /// </summary>
        public HighScoreService HighScoreService { get; private set; }
        
        /// <summary>
        /// Событие обновления состояния игры.
        /// </summary>
        public event EventHandler<GameUpdateEventArgs>? GameUpdated;
        
        /// <summary>
        /// Событие необходимости перерисовки.
        /// </summary>
        public event EventHandler? RedrawRequired;
        
        /// <summary>
        /// Событие окончания игры.
        /// </summary>
        public event EventHandler<int>? GameOver;
        
        /// <summary>
        /// Создаёт новый игровой сервис.
        /// </summary>
        public GameService()
        {
            Board = new GameBoard(20, 20);
            Snake = new Snake(Board.GetCenterPosition());
            FoodItems = new List<Food>();
            HighScoreService = new HighScoreService();
            State = GameState.Menu;
            CurrentMode = GameMode.Classic;
            
            // Настройка игрового таймера
            _gameTimer = new DispatcherTimer();
            _gameTimer.Tick += GameLoop;
            UpdateTimerInterval();
            
            // Настройка таймера времени
            _timeTimer = new DispatcherTimer();
            _timeTimer.Interval = TimeSpan.FromSeconds(1);
            _timeTimer.Tick += (s, e) => GameTimeSeconds++;
        }
        
        /// <summary>
        /// Устанавливает режим игры.
        /// </summary>
        /// <param name="mode">Режим игры</param>
        public void SetGameMode(GameMode mode)
        {
            CurrentMode = mode;
        }
        
        /// <summary>
        /// Обновляет интервал таймера на основе текущей скорости.
        /// </summary>
        private void UpdateTimerInterval()
        {
            int interval = (int)(_baseSpeed / _speedMultiplier);
            interval = Math.Max(50, Math.Min(300, interval)); // Ограничиваем диапазон
            _gameTimer.Interval = TimeSpan.FromMilliseconds(interval);
        }
        
        /// <summary>
        /// Запускает новую игру.
        /// </summary>
        public void StartNewGame()
        {
            Score = 0;
            GameTimeSeconds = 0;
            _speedMultiplier = 1.0;
            
            Snake.Reset(Board.GetCenterPosition());
            FoodItems.Clear();
            SpawnFood();
            
            State = GameState.Playing;
            UpdateTimerInterval();
            _gameTimer.Start();
            _timeTimer.Start();
            
            OnGameUpdated();
            OnRedrawRequired();
        }
        
        /// <summary>
        /// Ставит игру на паузу или снимает с паузы.
        /// </summary>
        public void TogglePause()
        {
            if (State == GameState.Playing)
            {
                State = GameState.Paused;
                _gameTimer.Stop();
                _timeTimer.Stop();
            }
            else if (State == GameState.Paused)
            {
                State = GameState.Playing;
                _gameTimer.Start();
                _timeTimer.Start();
            }
            
            OnGameUpdated();
        }
        
        /// <summary>
        /// Останавливает игру.
        /// </summary>
        public void StopGame()
        {
            _gameTimer.Stop();
            _timeTimer.Stop();
            State = GameState.Menu;
            OnGameUpdated();
        }
        
        /// <summary>
        /// Устанавливает направление движения змейки.
        /// </summary>
        /// <param name="direction">Новое направление</param>
        public void SetDirection(Direction direction)
        {
            if (State == GameState.Playing)
            {
                Snake.SetDirection(direction);
            }
        }
        
        /// <summary>
        /// Главный игровой цикл.
        /// </summary>
        private void GameLoop(object? sender, EventArgs e)
        {
            if (State != GameState.Playing)
                return;
            
            // Проверяем истечение эффекта скорости
            if (_speedMultiplier != 1.0 && DateTime.Now > _speedEffectEndTime)
            {
                _speedMultiplier = 1.0;
                UpdateTimerInterval();
            }
            
            // Перемещаем змейку
            Position newHead = Snake.Move();
            
            // Проверяем столкновение со стеной
            if (Board.CheckWallCollision(newHead))
            {
                EndGame();
                return;
            }
            
            // Проверяем столкновение с собой
            if (Snake.CheckSelfCollision())
            {
                EndGame();
                return;
            }
            
            // Проверяем поедание еды
            var eatenFood = FoodItems.FirstOrDefault(f => newHead.Equals(f.Position));
            if (eatenFood != null)
            {
                EatFood(eatenFood);
                FoodItems.Remove(eatenFood);
                SpawnFood();
            }
            
            OnGameUpdated();
            OnRedrawRequired();
        }
        
        /// <summary>
        /// Обрабатывает поедание еды.
        /// </summary>
        private void EatFood(Food food)
        {
            Score += food.Points;
            
            if (food.GrowthAmount > 0)
            {
                Snake.Grow(food.GrowthAmount);
            }
            
            if (food.SpeedMultiplier != 1.0 && food.EffectDuration > 0)
            {
                _speedMultiplier = food.SpeedMultiplier;
                _speedEffectEndTime = DateTime.Now.AddMilliseconds(food.EffectDuration);
                UpdateTimerInterval();
            }
        }
        
        /// <summary>
        /// Создаёт новую еду на поле до достижения максимума.
        /// </summary>
        private void SpawnFood()
        {
            while (FoodItems.Count < MaxFoodCount)
            {
                var occupiedPositions = Snake.Body.Concat(FoodItems.Select(f => f.Position));
                var newFood = Board.SpawnFood(occupiedPositions);
                if (newFood != null)
                {
                    FoodItems.Add(newFood);
                }
                else
                {
                    break; // Нет свободных позиций
                }
            }
        }
        
        /// <summary>
        /// Завершает игру.
        /// </summary>
        private void EndGame()
        {
            _gameTimer.Stop();
            _timeTimer.Stop();
            State = GameState.GameOver;
            
            OnGameUpdated();
            GameOver?.Invoke(this, Score);
        }
        
        /// <summary>
        /// Устанавливает скорость игры.
        /// </summary>
        /// <param name="speed">Скорость (1-10)</param>
        public void SetSpeed(int speed)
        {
            speed = Math.Max(1, Math.Min(10, speed));
            _baseSpeed = 250 - (speed * 20); // От 230 до 50 мс
            UpdateTimerInterval();
        }
        
        /// <summary>
        /// Устанавливает размер поля.
        /// </summary>
        /// <param name="width">Ширина</param>
        /// <param name="height">Высота</param>
        public void SetBoardSize(int width, int height)
        {
            Board.Resize(width, height);
        }
        
        /// <summary>
        /// Добавляет результат в таблицу рекордов.
        /// </summary>
        /// <param name="playerName">Имя игрока</param>
        /// <returns>True, если результат попал в таблицу</returns>
        public bool AddHighScore(string playerName)
        {
            var entry = new HighScoreEntry(playerName, Score, Snake.Length, GameTimeSeconds);
            return HighScoreService.AddEntry(entry);
        }
        
        /// <summary>
        /// Вызывает событие обновления игры.
        /// </summary>
        private void OnGameUpdated()
        {
            GameUpdated?.Invoke(this, new GameUpdateEventArgs
            {
                Score = Score,
                SnakeLength = Snake.Length,
                State = State
            });
        }
        
        /// <summary>
        /// Вызывает событие перерисовки.
        /// </summary>
        private void OnRedrawRequired()
        {
            RedrawRequired?.Invoke(this, EventArgs.Empty);
        }
    }
}
