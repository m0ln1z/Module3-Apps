namespace Module3_Apps.Facade;

/// <summary>
/// Фасад для упрощения управления домашним кинотеатром
/// </summary>
public class HomeTheaterFacade
{
    private AudioSystem _audioSystem;
    private VideoProjector _videoProjector;
    private LightingSystem _lightingSystem;

    public HomeTheaterFacade(AudioSystem audioSystem, VideoProjector videoProjector, LightingSystem lightingSystem)
    {
        _audioSystem = audioSystem;
        _videoProjector = videoProjector;
        _lightingSystem = lightingSystem;
    }

    /// <summary>
    /// Включить кинотеатр (упрощенный метод)
    /// </summary>
    public void WatchMovie()
    {
        Console.WriteLine("\n=== Включение режима просмотра фильма ===");
        _videoProjector.TurnOn();
        _videoProjector.SetInputSource("Blu-ray");
        _videoProjector.SetBrightness(80);
        
        _audioSystem.TurnOn();
        _audioSystem.SetVolume(70);
        _audioSystem.SetMode("Surround Sound");
        
        _lightingSystem.Dim();
        Console.WriteLine("=== Готово к просмотру фильма ===\n");
    }

    /// <summary>
    /// Выключить кинотеатр (упрощенный метод)
    /// </summary>
    public void EndMovie()
    {
        Console.WriteLine("\n=== Выключение режима просмотра фильма ===");
        _videoProjector.TurnOff();
        _audioSystem.TurnOff();
        _lightingSystem.TurnOn();
        _lightingSystem.SetBrightness(100);
        Console.WriteLine("=== Кинотеатр выключен ===\n");
    }

    /// <summary>
    /// Включить режим прослушивания музыки
    /// </summary>
    public void ListenToMusic()
    {
        Console.WriteLine("\n=== Включение режима прослушивания музыки ===");
        _audioSystem.TurnOn();
        _audioSystem.SetVolume(60);
        _audioSystem.SetMode("Stereo");
        
        _lightingSystem.TurnOn();
        _lightingSystem.SetBrightness(30);
        _lightingSystem.SetColor("Blue");
        
        Console.WriteLine("=== Готово к прослушиванию музыки ===\n");
    }

    /// <summary>
    /// Включить игровой режим
    /// </summary>
    public void PlayGame()
    {
        Console.WriteLine("\n=== Включение игрового режима ===");
        _videoProjector.TurnOn();
        _videoProjector.SetInputSource("HDMI");
        _videoProjector.SetBrightness(100);
        
        _audioSystem.TurnOn();
        _audioSystem.SetVolume(80);
        _audioSystem.SetMode("Game Mode");
        
        _lightingSystem.TurnOn();
        _lightingSystem.SetBrightness(50);
        Console.WriteLine("=== Готово к игре ===\n");
    }
}

