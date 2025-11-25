namespace Module3_Apps.Decorator;

/// <summary>
/// Базовый напиток - кофе
/// </summary>
public class Coffee : IBeverage
{
    public double GetCost()
    {
        return 50.0;  // Стоимость кофе
    }

    public string GetDescription()
    {
        return "Coffee";
    }
}

