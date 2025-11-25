namespace Module3_Apps.Decorator;

/// <summary>
/// Декоратор для добавления сахара
/// </summary>
public class SugarDecorator : BeverageDecorator
{
    public SugarDecorator(IBeverage beverage) : base(beverage) { }

    public override double GetCost()
    {
        return base.GetCost() + 5.0;  // Стоимость с добавлением сахара
    }

    public override string GetDescription()
    {
        return base.GetDescription() + ", Sugar";
    }
}

