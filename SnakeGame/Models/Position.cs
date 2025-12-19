using System;

namespace SnakeGame.Models
{
    /// <summary>
    /// Модель позиции на игровом поле.
    /// Представляет координаты клетки в сетке игры.
    /// </summary>
    public class Position : IEquatable<Position>
    {
        /// <summary>
        /// Координата X (столбец)
        /// </summary>
        public int X { get; set; }
        
        /// <summary>
        /// Координата Y (строка)
        /// </summary>
        public int Y { get; set; }
        
        /// <summary>
        /// Создаёт новую позицию с указанными координатами.
        /// </summary>
        /// <param name="x">Координата X</param>
        /// <param name="y">Координата Y</param>
        public Position(int x, int y)
        {
            X = x;
            Y = y;
        }
        
        /// <summary>
        /// Создаёт копию позиции.
        /// </summary>
        public Position Clone()
        {
            return new Position(X, Y);
        }
        
        /// <summary>
        /// Проверяет равенство двух позиций.
        /// </summary>
        public bool Equals(Position? other)
        {
            if (other is null) return false;
            return X == other.X && Y == other.Y;
        }
        
        /// <summary>
        /// Проверяет равенство с другим объектом.
        /// </summary>
        public override bool Equals(object? obj)
        {
            return Equals(obj as Position);
        }
        
        /// <summary>
        /// Возвращает хеш-код позиции.
        /// </summary>
        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }
        
        /// <summary>
        /// Возвращает строковое представление позиции.
        /// </summary>
        public override string ToString()
        {
            return $"({X}, {Y})";
        }
        
        /// <summary>
        /// Оператор сравнения на равенство.
        /// </summary>
        public static bool operator ==(Position? left, Position? right)
        {
            if (left is null) return right is null;
            return left.Equals(right);
        }
        
        /// <summary>
        /// Оператор сравнения на неравенство.
        /// </summary>
        public static bool operator !=(Position? left, Position? right)
        {
            return !(left == right);
        }
    }
}
