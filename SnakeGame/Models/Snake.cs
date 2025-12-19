using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using SnakeGame.Enums;

namespace SnakeGame.Models
{
    /// <summary>
    /// Модель змейки.
    /// Содержит логику движения, роста и проверки столкновений.
    /// </summary>
    public class Snake : IGameObject
    {
        /// <summary>
        /// Тело змейки - список позиций сегментов (голова - первый элемент).
        /// </summary>
        public List<Position> Body { get; private set; }
        
        /// <summary>
        /// Текущее направление движения.
        /// </summary>
        public Direction CurrentDirection { get; private set; }
        
        /// <summary>
        /// Следующее направление (буферизация ввода).
        /// </summary>
        public Direction NextDirection { get; private set; }
        
        /// <summary>
        /// Позиция головы змейки.
        /// </summary>
        public Position Position => Body.First();
        
        /// <summary>
        /// Цвет головы змейки.
        /// </summary>
        public Brush Color => new SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80));
        
        /// <summary>
        /// Цвет тела змейки.
        /// </summary>
        public Brush BodyColor => new SolidColorBrush(System.Windows.Media.Color.FromRgb(139, 195, 74));
        
        /// <summary>
        /// Длина змейки.
        /// </summary>
        public int Length => Body.Count;
        
        /// <summary>
        /// Количество сегментов для добавления при следующем движении.
        /// </summary>
        private int _growthPending;
        
        /// <summary>
        /// Создаёт новую змейку с начальной позицией и направлением.
        /// </summary>
        /// <param name="startPosition">Начальная позиция головы</param>
        /// <param name="initialLength">Начальная длина змейки</param>
        /// <param name="direction">Начальное направление</param>
        public Snake(Position startPosition, int initialLength = 3, Direction direction = Direction.Right)
        {
            Body = new List<Position>();
            CurrentDirection = direction;
            NextDirection = direction;
            _growthPending = 0;
            
            // Создаём начальное тело змейки
            for (int i = 0; i < initialLength; i++)
            {
                int offsetX = direction switch
                {
                    Direction.Right => -i,
                    Direction.Left => i,
                    _ => 0
                };
                int offsetY = direction switch
                {
                    Direction.Down => -i,
                    Direction.Up => i,
                    _ => 0
                };
                
                Body.Add(new Position(startPosition.X + offsetX, startPosition.Y + offsetY));
            }
        }
        
        /// <summary>
        /// Устанавливает новое направление движения.
        /// Предотвращает разворот на 180 градусов.
        /// </summary>
        /// <param name="newDirection">Новое направление</param>
        public void SetDirection(Direction newDirection)
        {
            // Проверяем, не является ли новое направление противоположным текущему
            bool isOpposite = (CurrentDirection == Direction.Up && newDirection == Direction.Down) ||
                              (CurrentDirection == Direction.Down && newDirection == Direction.Up) ||
                              (CurrentDirection == Direction.Left && newDirection == Direction.Right) ||
                              (CurrentDirection == Direction.Right && newDirection == Direction.Left);
            
            if (!isOpposite)
            {
                NextDirection = newDirection;
            }
        }
        
        /// <summary>
        /// Перемещает змейку на одну клетку в текущем направлении.
        /// </summary>
        /// <returns>Новая позиция головы</returns>
        public Position Move()
        {
            // Применяем буферизованное направление
            CurrentDirection = NextDirection;
            
            // Вычисляем новую позицию головы
            Position head = Body.First();
            Position newHead = CurrentDirection switch
            {
                Direction.Up => new Position(head.X, head.Y - 1),
                Direction.Down => new Position(head.X, head.Y + 1),
                Direction.Left => new Position(head.X - 1, head.Y),
                Direction.Right => new Position(head.X + 1, head.Y),
                _ => head.Clone()
            };
            
            // Добавляем новую голову
            Body.Insert(0, newHead);
            
            // Удаляем хвост, если нет отложенного роста
            if (_growthPending > 0)
            {
                _growthPending--;
            }
            else
            {
                Body.RemoveAt(Body.Count - 1);
            }
            
            return newHead;
        }
        
        /// <summary>
        /// Увеличивает змейку на указанное количество сегментов.
        /// </summary>
        /// <param name="amount">Количество сегментов для добавления</param>
        public void Grow(int amount = 1)
        {
            _growthPending += amount;
        }
        
        /// <summary>
        /// Проверяет столкновение головы с телом.
        /// </summary>
        /// <returns>True, если змейка столкнулась сама с собой</returns>
        public bool CheckSelfCollision()
        {
            Position head = Body.First();
            // Проверяем столкновение головы с остальными сегментами
            return Body.Skip(1).Any(segment => segment.Equals(head));
        }
        
        /// <summary>
        /// Проверяет, находится ли указанная позиция на теле змейки.
        /// </summary>
        /// <param name="position">Проверяемая позиция</param>
        /// <returns>True, если позиция занята змейкой</returns>
        public bool IsOnBody(Position position)
        {
            return Body.Any(segment => segment.Equals(position));
        }
        
        /// <summary>
        /// Сбрасывает змейку в начальное состояние.
        /// </summary>
        /// <param name="startPosition">Новая начальная позиция</param>
        /// <param name="initialLength">Начальная длина</param>
        /// <param name="direction">Начальное направление</param>
        public void Reset(Position startPosition, int initialLength = 3, Direction direction = Direction.Right)
        {
            Body.Clear();
            CurrentDirection = direction;
            NextDirection = direction;
            _growthPending = 0;
            
            for (int i = 0; i < initialLength; i++)
            {
                int offsetX = direction switch
                {
                    Direction.Right => -i,
                    Direction.Left => i,
                    _ => 0
                };
                int offsetY = direction switch
                {
                    Direction.Down => -i,
                    Direction.Up => i,
                    _ => 0
                };
                
                Body.Add(new Position(startPosition.X + offsetX, startPosition.Y + offsetY));
            }
        }
    }
}
