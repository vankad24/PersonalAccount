
namespace PersonalAccount.Domain;

/// <summary>
/// Отдельный класс для реализации общих методов в рамках приложения.
/// </summary>
public static class CurrentApplication
{

	/// <summary>
	/// Отобразить логотип приложения.
	/// </summary>
	public static void ShowLogo()
	{
		Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("Баба жук приветствует вас!");
		Console.WriteLine( GetLogo() );
		Console.ResetColor();
		Console.WriteLine( $"The Molo4ko Production Software ©" );
		Console.WriteLine( $"Все права не защищены." );
		Console.WriteLine( $"Version: {CurrentVersion()}" );
	}

    public static string GetLogo()
    {
        string path = "./Data/ladybug";

        // читаем весь файл в одну строку
        string text = File.ReadAllText(path);

        return text;
    }


    /// <summary>
    /// Получить текущую версию сборки приложения.
    /// </summary>
    /// <returns></returns>
    public static string CurrentVersion()
	{
		var assembly = typeof(CurrentApplication).Assembly;
        string version = assembly?.GetName()?.Version?.ToString() ?? "1.0.0.0";
		return version;
	}

}
