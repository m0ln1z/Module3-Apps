namespace Module3_Apps.Decorator;

/// <summary>
/// Декоратор для добавления карамели
/// </summary>
public class CaramelDecorator : BeverageDecorator
{
    public CaramelDecorator(IBeverage beverage) : base(beverage) { }

    public override double GetCost()
    {
        return base.GetCost() + 13.0;  // Стоимость с добавлением карамели
    }

    public override string GetDescription()
    {
        return base.GetDescription() + ", Caramel";
    }
}

