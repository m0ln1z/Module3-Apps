namespace Module3_Apps.Facade;

/// <summary>
/// Подсистема управления освещением
/// </summary>
public class LightingSystem
{
    private bool _isOn;
    private int _brightness;
    private string _color;

    public LightingSystem()
    {
        _isOn = false;
        _brightness = 100;
        _color = "White";
    }

    public void TurnOn()
    {
        _isOn = true;
        Console.WriteLine("Lighting System: Включено");
    }

    public void TurnOff()
    {
        _isOn = false;
        Console.WriteLine("Lighting System: Выключено");
    }

    public void SetBrightness(int brightness)
    {
        _brightness = Math.Clamp(brightness, 0, 100);
        Console.WriteLine($"Lighting System: Яркость установлена на {_brightness}%");
    }

    public void SetColor(string color)
    {
        _color = color;
        Console.WriteLine($"Lighting System: Цвет установлен на {color}");
    }

    public void Dim()
    {
        _brightness = 10;
        Console.WriteLine("Lighting System: Освещение приглушено");
    }

    public bool IsOn => _isOn;
    public int Brightness => _brightness;
    public string Color => _color;
}

