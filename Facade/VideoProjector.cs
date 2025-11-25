namespace Module3_Apps.Facade;

/// <summary>
/// Подсистема управления видеопроектором
/// </summary>
public class VideoProjector
{
    private bool _isOn;
    private string _inputSource;
    private int _brightness;

    public VideoProjector()
    {
        _isOn = false;
        _inputSource = "HDMI";
        _brightness = 50;
    }

    public void TurnOn()
    {
        _isOn = true;
        Console.WriteLine("Video Projector: Включен");
    }

    public void TurnOff()
    {
        _isOn = false;
        Console.WriteLine("Video Projector: Выключен");
    }

    public void SetInputSource(string source)
    {
        _inputSource = source;
        Console.WriteLine($"Video Projector: Источник установлен на {source}");
    }

    public void SetBrightness(int brightness)
    {
        _brightness = Math.Clamp(brightness, 0, 100);
        Console.WriteLine($"Video Projector: Яркость установлена на {_brightness}%");
    }

    public bool IsOn => _isOn;
    public string InputSource => _inputSource;
    public int Brightness => _brightness;
}

