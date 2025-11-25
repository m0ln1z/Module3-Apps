namespace Module3_Apps.Decorator;

/// <summary>
/// Декоратор для добавления ванили
/// </summary>
public class VanillaDecorator : BeverageDecorator
{
    public VanillaDecorator(IBeverage beverage) : base(beverage) { }

    public override double GetCost()
    {
        return base.GetCost() + 12.0;  // Стоимость с добавлением ванили
    }

    public override string GetDescription()
    {
        return base.GetDescription() + ", Vanilla";
    }
}

