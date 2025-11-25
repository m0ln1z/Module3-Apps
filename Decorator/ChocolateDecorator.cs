namespace Module3_Apps.Decorator;

/// <summary>
/// Декоратор для добавления шоколада
/// </summary>
public class ChocolateDecorator : BeverageDecorator
{
    public ChocolateDecorator(IBeverage beverage) : base(beverage) { }

    public override double GetCost()
    {
        return base.GetCost() + 15.0;  // Стоимость с добавлением шоколада
    }

    public override string GetDescription()
    {
        return base.GetDescription() + ", Chocolate";
    }
}

