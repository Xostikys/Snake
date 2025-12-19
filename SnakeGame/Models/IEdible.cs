using SnakeGame.Enums;

namespace SnakeGame.Models
{
    /// <summary>
    /// Интерфейс для поедаемых объектов (еды).
    /// Расширяет базовый интерфейс игровых объектов.
    /// </summary>
    public interface IEdible : IGameObject
    {
        /// <summary>
        /// Тип еды.
        /// </summary>
        FoodType FoodType { get; }
        
        /// <summary>
        /// Количество очков за поедание.
        /// </summary>
        int Points { get; }
        
        /// <summary>
        /// На сколько сегментов увеличивается змейка.
        /// </summary>
        int GrowthAmount { get; }
        
        /// <summary>
        /// Эффект на скорость (множитель, 1.0 = без изменений).
        /// </summary>
        double SpeedMultiplier { get; }
        
        /// <summary>
        /// Длительность эффекта в миллисекундах (0 = мгновенный эффект).
        /// </summary>
        int EffectDuration { get; }
    }
}
