using Module3_Apps.Decorator;
using Module3_Apps.Facade;

namespace Module3_Apps;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
        Console.WriteLine("║     Демонстрация паттернов проектирования              ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════╝\n");

        // ========== ПАТТЕРН ДЕКОРАТОР ==========
        Console.WriteLine("═══════════════════════════════════════════════════════════");
        Console.WriteLine("ПАТТЕРН ДЕКОРАТОР - Система оформления заказа в кафе");
        Console.WriteLine("═══════════════════════════════════════════════════════════\n");

        TestDecoratorPattern();

        Console.WriteLine("\n\n");

        // ========== ПАТТЕРН ФАСАД ==========
        Console.WriteLine("═══════════════════════════════════════════════════════════");
        Console.WriteLine("ПАТТЕРН ФАСАД - Система управления домашним кинотеатром");
        Console.WriteLine("═══════════════════════════════════════════════════════════\n");

        TestFacadePattern();
    }

    /// <summary>
    /// Тестирование паттерна Декоратор
    /// </summary>
    static void TestDecoratorPattern()
    {
        Console.WriteLine("--- Тест 1: Базовый кофе ---");
        IBeverage beverage1 = new Coffee();
        Console.WriteLine($"{beverage1.GetDescription()} : {beverage1.GetCost():F2} руб.\n");

        Console.WriteLine("--- Тест 2: Кофе с молоком и сахаром ---");
        IBeverage beverage2 = new Coffee();
        beverage2 = new MilkDecorator(beverage2);
        beverage2 = new SugarDecorator(beverage2);
        Console.WriteLine($"{beverage2.GetDescription()} : {beverage2.GetCost():F2} руб.\n");

        Console.WriteLine("--- Тест 3: Кофе с молоком, сахаром и шоколадом ---");
        IBeverage beverage3 = new Coffee();
        beverage3 = new MilkDecorator(beverage3);
        beverage3 = new SugarDecorator(beverage3);
        beverage3 = new ChocolateDecorator(beverage3);
        Console.WriteLine($"{beverage3.GetDescription()} : {beverage3.GetCost():F2} руб.\n");

        Console.WriteLine("--- Тест 4: Кофе с ванилью и корицей ---");
        IBeverage beverage4 = new Coffee();
        beverage4 = new VanillaDecorator(beverage4);
        beverage4 = new CinnamonDecorator(beverage4);
        Console.WriteLine($"{beverage4.GetDescription()} : {beverage4.GetCost():F2} руб.\n");

        Console.WriteLine("--- Тест 5: Кофе со всеми добавками ---");
        IBeverage beverage5 = new Coffee();
        beverage5 = new MilkDecorator(beverage5);
        beverage5 = new SugarDecorator(beverage5);
        beverage5 = new ChocolateDecorator(beverage5);
        beverage5 = new VanillaDecorator(beverage5);
        beverage5 = new CinnamonDecorator(beverage5);
        beverage5 = new CaramelDecorator(beverage5);
        Console.WriteLine($"{beverage5.GetDescription()} : {beverage5.GetCost():F2} руб.\n");

        Console.WriteLine("--- Тест 6: Кофе с карамелью ---");
        IBeverage beverage6 = new Coffee();
        beverage6 = new CaramelDecorator(beverage6);
        beverage6 = new MilkDecorator(beverage6);
        Console.WriteLine($"{beverage6.GetDescription()} : {beverage6.GetCost():F2} руб.\n");
    }

    /// <summary>
    /// Тестирование паттерна Фасад
    /// </summary>
    static void TestFacadePattern()
    {
        // Создаем подсистемы
        AudioSystem audioSystem = new AudioSystem();
        VideoProjector videoProjector = new VideoProjector();
        LightingSystem lightingSystem = new LightingSystem();

        // Создаем фасад
        HomeTheaterFacade homeTheater = new HomeTheaterFacade(audioSystem, videoProjector, lightingSystem);

        // Демонстрация работы через фасад
        Console.WriteLine("Демонстрация 1: Включение режима просмотра фильма");
        homeTheater.WatchMovie();

        Console.WriteLine("Демонстрация 2: Выключение режима просмотра фильма");
        homeTheater.EndMovie();

        Console.WriteLine("Демонстрация 3: Включение режима прослушивания музыки");
        homeTheater.ListenToMusic();

        Console.WriteLine("Демонстрация 4: Включение игрового режима");
        homeTheater.PlayGame();

        // Демонстрация работы без фасада (сложный способ)
        Console.WriteLine("\n--- Сравнение: Управление без фасада (сложный способ) ---");
        Console.WriteLine("Для включения кинотеатра нужно:");
        Console.WriteLine("1. Включить видеопроектор");
        videoProjector.TurnOn();
        Console.WriteLine("2. Установить источник");
        videoProjector.SetInputSource("Blu-ray");
        Console.WriteLine("3. Настроить яркость");
        videoProjector.SetBrightness(80);
        Console.WriteLine("4. Включить аудиосистему");
        audioSystem.TurnOn();
        Console.WriteLine("5. Установить громкость");
        audioSystem.SetVolume(70);
        Console.WriteLine("6. Установить режим звука");
        audioSystem.SetMode("Surround Sound");
        Console.WriteLine("7. Приглушить освещение");
        lightingSystem.Dim();
        Console.WriteLine("\nКак видно, без фасада требуется много шагов!\n");
    }
}

