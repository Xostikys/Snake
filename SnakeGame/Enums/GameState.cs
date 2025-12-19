namespace SnakeGame.Enums
{
    /// <summary>
    /// Перечисление состояний игры.
    /// </summary>
    public enum GameState
    {
        /// <summary>
        /// Игра не начата, отображается меню
        /// </summary>
        Menu,
        
        /// <summary>
        /// Игра активна
        /// </summary>
        Playing,
        
        /// <summary>
        /// Игра на паузе
        /// </summary>
        Paused,
        
        /// <summary>
        /// Игра окончена
        /// </summary>
        GameOver
    }
}
