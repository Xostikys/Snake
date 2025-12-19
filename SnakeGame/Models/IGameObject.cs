using System.Windows.Media;

namespace SnakeGame.Models
{
    /// <summary>
    /// Интерфейс для всех игровых объектов на поле.
    /// Определяет базовые свойства, необходимые для отображения.
    /// </summary>
    public interface IGameObject
    {
        /// <summary>
        /// Позиция объекта на игровом поле.
        /// </summary>
        Position Position { get; }
        
        /// <summary>
        /// Цвет объекта для отрисовки.
        /// </summary>
        Brush Color { get; }
    }
}
