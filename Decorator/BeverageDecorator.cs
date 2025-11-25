namespace Module3_Apps.Decorator;

/// <summary>
/// Абстрактный декоратор для напитков
/// </summary>
public abstract class BeverageDecorator : IBeverage
{
    protected IBeverage _beverage;

    public BeverageDecorator(IBeverage beverage)
    {
        _beverage = beverage;
    }

    public virtual double GetCost()
    {
        return _beverage.GetCost();  // Стоимость основного напитка
    }

    public virtual string GetDescription()
    {
        return _beverage.GetDescription();  // Описание основного напитка
    }
}

