namespace Module3_Apps.Decorator;

/// <summary>
/// Декоратор для добавления молока
/// </summary>
public class MilkDecorator : BeverageDecorator
{
    public MilkDecorator(IBeverage beverage) : base(beverage) { }

    public override double GetCost()
    {
        return base.GetCost() + 10.0;  // Стоимость с добавлением молока
    }

    public override string GetDescription()
    {
        return base.GetDescription() + ", Milk";
    }
}

