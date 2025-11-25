namespace Module3_Apps.Decorator;

/// <summary>
/// Декоратор для добавления корицы
/// </summary>
public class CinnamonDecorator : BeverageDecorator
{
    public CinnamonDecorator(IBeverage beverage) : base(beverage) { }

    public override double GetCost()
    {
        return base.GetCost() + 8.0;  // Стоимость с добавлением корицы
    }

    public override string GetDescription()
    {
        return base.GetDescription() + ", Cinnamon";
    }
}

