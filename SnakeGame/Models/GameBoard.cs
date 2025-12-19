using System;
using System.Collections.Generic;
using System.Linq;
using SnakeGame.Enums;

namespace SnakeGame.Models
{
    /// <summary>
    /// Модель игрового поля.
    /// Управляет размерами поля, границами и генерацией еды.
    /// </summary>
    public class GameBoard
    {
        /// <summary>
        /// Ширина поля (количество клеток).
        /// </summary>
        public int Width { get; private set; }
        
        /// <summary>
        /// Высота поля (количество клеток).
        /// </summary>
        public int Height { get; private set; }
        
        /// <summary>
        /// Генератор случайных чисел.
        /// </summary>
        private readonly Random _random;
        
        /// <summary>
        /// Вероятности появления различных типов еды (в процентах).
        /// </summary>
        private readonly Dictionary<FoodType, int> _foodProbabilities;
        
        /// <summary>
        /// Создаёт новое игровое поле с указанными размерами.
        /// </summary>
        /// <param name="width">Ширина поля</param>
        /// <param name="height">Высота поля</param>
        public GameBoard(int width = 20, int height = 20)
        {
            Width = width;
            Height = height;
            _random = new Random();
            
            // Настройка вероятностей появления еды
            _foodProbabilities = new Dictionary<FoodType, int>
            {
                { FoodType.Apple, 50 },        // 50% - обычное яблоко
                { FoodType.GoldenApple, 15 },  // 15% - золотое яблоко
                { FoodType.SpeedBoost, 12 },   // 12% - ускоритель
                { FoodType.BonusStar, 10 },    // 10% - бонус-звезда
                { FoodType.SlowDown, 13 }      // 13% - замедлитель
            };
        }
        
        /// <summary>
        /// Проверяет, находится ли позиция в границах поля.
        /// </summary>
        /// <param name="position">Проверяемая позиция</param>
        /// <returns>True, если позиция в границах</returns>
        public bool IsInBounds(Position position)
        {
            return position.X >= 0 && position.X < Width &&
                   position.Y >= 0 && position.Y < Height;
        }
        
        /// <summary>
        /// Проверяет столкновение с границами поля.
        /// </summary>
        /// <param name="position">Проверяемая позиция</param>
        /// <returns>True, если произошло столкновение с границей</returns>
        public bool CheckWallCollision(Position position)
        {
            return !IsInBounds(position);
        }
        
        /// <summary>
        /// Генерирует случайную позицию для еды, избегая занятых клеток.
        /// </summary>
        /// <param name="occupiedPositions">Список занятых позиций</param>
        /// <returns>Свободная случайная позиция или null, если свободных нет</returns>
        public Position? GenerateRandomPosition(IEnumerable<Position> occupiedPositions)
        {
            var occupied = occupiedPositions.ToHashSet();
            var freePositions = new List<Position>();
            
            // Собираем все свободные позиции
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    var pos = new Position(x, y);
                    if (!occupied.Any(p => p.Equals(pos)))
                    {
                        freePositions.Add(pos);
                    }
                }
            }
            
            if (freePositions.Count == 0)
                return null;
            
            return freePositions[_random.Next(freePositions.Count)];
        }
        
        /// <summary>
        /// Генерирует случайный тип еды согласно вероятностям.
        /// </summary>
        /// <returns>Случайный тип еды</returns>
        public FoodType GenerateRandomFoodType()
        {
            int roll = _random.Next(100);
            int cumulative = 0;
            
            foreach (var kvp in _foodProbabilities)
            {
                cumulative += kvp.Value;
                if (roll < cumulative)
                {
                    return kvp.Key;
                }
            }
            
            return FoodType.Apple; // По умолчанию
        }
        
        /// <summary>
        /// Создаёт новый объект еды на случайной свободной позиции.
        /// </summary>
        /// <param name="occupiedPositions">Список занятых позиций</param>
        /// <returns>Новый объект еды или null, если негде разместить</returns>
        public Food? SpawnFood(IEnumerable<Position> occupiedPositions)
        {
            var position = GenerateRandomPosition(occupiedPositions);
            if (position == null)
                return null;
            
            var foodType = GenerateRandomFoodType();
            return new Food(position, foodType);
        }
        
        /// <summary>
        /// Возвращает центральную позицию поля.
        /// </summary>
        /// <returns>Позиция центра поля</returns>
        public Position GetCenterPosition()
        {
            return new Position(Width / 2, Height / 2);
        }
        
        /// <summary>
        /// Изменяет размеры поля.
        /// </summary>
        /// <param name="width">Новая ширина</param>
        /// <param name="height">Новая высота</param>
        public void Resize(int width, int height)
        {
            Width = Math.Max(10, width);
            Height = Math.Max(10, height);
        }
    }
}
