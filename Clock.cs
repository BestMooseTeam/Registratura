using System.Diagnostics;

/// <summary>Общий секундомер для наглядности async: показывает, сколько прошло времени.</summary>
public static class Clock
{
    private static readonly Stopwatch _sw = Stopwatch.StartNew();

    /// <summary>Сбросить отсчёт перед замером.</summary>
    public static void Restart() => _sw.Restart();

    /// <summary>Напечатать строку с меткой времени в формате [0.0 с].</summary>
    public static void Log(string text) =>
        Console.WriteLine($"[{_sw.Elapsed.TotalSeconds:0.0} с] {text}");
}
