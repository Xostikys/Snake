using System.Windows.Media;
using SnakeGame.Enums;

namespace SnakeGame.Models
{
    /// <summary>
    /// Модель поедаемого объекта (еды).
    /// Реализует интерфейсы IEdible и IGameObject.
    /// </summary>
    public class Food : IEdible
    {
        /// <summary>
        /// Позиция еды на игровом поле.
        /// </summary>
        public Position Position { get; private set; }
        
        /// <summary>
        /// Тип еды.
        /// </summary>
        public FoodType FoodType { get; private set; }
        
        /// <summary>
        /// Цвет для отрисовки (зависит от типа еды).
        /// </summary>
        public Brush Color { get; private set; }
        
        /// <summary>
        /// Количество очков за поедание.
        /// </summary>
        public int Points { get; private set; }
        
        /// <summary>
        /// На сколько сегментов увеличивается змейка.
        /// </summary>
        public int GrowthAmount { get; private set; }
        
        /// <summary>
        /// Эффект на скорость (множитель).
        /// </summary>
        public double SpeedMultiplier { get; private set; }
        
        /// <summary>
        /// Длительность эффекта в миллисекундах.
        /// </summary>
        public int EffectDuration { get; private set; }
        
        /// <summary>
        /// Создаёт новый объект еды указанного типа на заданной позиции.
        /// </summary>
        /// <param name="position">Позиция на игровом поле</param>
        /// <param name="foodType">Тип еды</param>
        public Food(Position position, FoodType foodType)
        {
            Position = position;
            FoodType = foodType;
            InitializeByType(foodType);
        }
        
        /// <summary>
        /// Инициализирует свойства еды в зависимости от её типа.
        /// </summary>
        private void InitializeByType(FoodType type)
        {
            switch (type)
            {
                case FoodType.Apple:
                    Color = new SolidColorBrush(System.Windows.Media.Color.FromRgb(220, 20, 60)); // Красный
                    Points = 10;
                    GrowthAmount = 1;
                    SpeedMultiplier = 1.0;
                    EffectDuration = 0;
                    break;
                    
                case FoodType.GoldenApple:
                    Color = new SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 215, 0)); // Золотой
                    Points = 30;
                    GrowthAmount = 1;
                    SpeedMultiplier = 1.0;
                    EffectDuration = 0;
                    break;
                    
                case FoodType.SpeedBoost:
                    Color = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 191, 255)); // Голубой
                    Points = 20;
                    GrowthAmount = 0;
                    SpeedMultiplier = 1.5; // Ускорение на 50%
                    EffectDuration = 5000; // 5 секунд
                    break;
                    
                case FoodType.BonusStar:
                    Color = new SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 105, 180)); // Розовый
                    Points = 50;
                    GrowthAmount = 3;
                    SpeedMultiplier = 1.0;
                    EffectDuration = 0;
                    break;
                    
                case FoodType.SlowDown:
                    Color = new SolidColorBrush(System.Windows.Media.Color.FromRgb(147, 112, 219)); // Фиолетовый
                    Points = 15;
                    GrowthAmount = 0;
                    SpeedMultiplier = 0.6; // Замедление на 40%
                    EffectDuration = 5000; // 5 секунд
                    break;
                    
                default:
                    Color = Brushes.White;
                    Points = 10;
                    GrowthAmount = 1;
                    SpeedMultiplier = 1.0;
                    EffectDuration = 0;
                    break;
            }
        }
        
        /// <summary>
        /// Возвращает название типа еды на русском языке.
        /// </summary>
        public string GetTypeName()
        {
            return FoodType switch
            {
                FoodType.Apple => "Яблоко",
                FoodType.GoldenApple => "Золотое яблоко",
                FoodType.SpeedBoost => "Ускоритель",
                FoodType.BonusStar => "Бонус-звезда",
                FoodType.SlowDown => "Замедлитель",
                _ => "Неизвестно"
            };
        }
    }
}
