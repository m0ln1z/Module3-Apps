namespace Module3_Apps.Decorator;

/// <summary>
/// Базовый интерфейс для всех напитков
/// </summary>
public interface IBeverage
{
    /// <summary>
    /// Получить стоимость напитка
    /// </summary>
    double GetCost();

    /// <summary>
    /// Получить описание напитка
    /// </summary>
    string GetDescription();
}

