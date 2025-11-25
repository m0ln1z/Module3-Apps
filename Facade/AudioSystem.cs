namespace Module3_Apps.Facade;

/// <summary>
/// Подсистема управления аудио
/// </summary>
public class AudioSystem
{
    private bool _isOn;
    private int _volume;
    private string _mode;

    public AudioSystem()
    {
        _isOn = false;
        _volume = 50;
        _mode = "Stereo";
    }

    public void TurnOn()
    {
        _isOn = true;
        Console.WriteLine("Audio System: Включена");
    }

    public void TurnOff()
    {
        _isOn = false;
        Console.WriteLine("Audio System: Выключена");
    }

    public void SetVolume(int volume)
    {
        _volume = Math.Clamp(volume, 0, 100);
        Console.WriteLine($"Audio System: Громкость установлена на {_volume}%");
    }

    public void SetMode(string mode)
    {
        _mode = mode;
        Console.WriteLine($"Audio System: Режим установлен на {_mode}");
    }

    public bool IsOn => _isOn;
    public int Volume => _volume;
    public string Mode => _mode;
}

