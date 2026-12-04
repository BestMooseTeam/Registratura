/// <summary>
/// Сохранение и загрузка очереди в текстовый файл (по одной строке на пациента).
/// Поля разделены табуляцией: талон, имя, телефон, приоритет, ПИН, полис, номер карты.
/// </summary>
public static class QueueStorage
{
    private const string FilePath = "queue.txt";

    /// <summary>Сохранить ожидающих в файл. Перезаписывает файл целиком.</summary>
    public static async Task SaveAsync(IEnumerable<Patient> patients)
    {
        var lines = patients.Select(Serialize);
        await File.WriteAllLinesAsync(FilePath, lines);
    }

    /// <summary>
    /// Загрузить очередь из файла. Если файла нет (первый запуск) — пустой список.
    /// Битые строки пропускаем, чтобы одна опечатка не уронила загрузку.
    /// </summary>
    public static async Task<List<Patient>> LoadAsync()
    {
        var result = new List<Patient>();
        if (!File.Exists(FilePath)) // учитываем отсутствие файла
            return result;

        var lines = await File.ReadAllLinesAsync(FilePath);
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;
            if (TryParse(line, out var patient))
                result.Add(patient);
        }
        return result;
    }

    private static string Serialize(Patient p) => string.Join('\t',
        p.Ticket.ToString(),
        p.Name,
        p.Phone ?? "",
        p.Priority ? "1" : "0",
        p.Pin ?? "",
        p.Policy is null ? "" : (p.Policy.Value ? "1" : "0"),
        p.CardNumber ?? "");

    private static bool TryParse(string line, out Patient patient)
    {
        patient = null!;
        var f = line.Split('\t');
        if (f.Length < 7 || !int.TryParse(f[0], out var ticket))
            return false;

        string? phone = f[2].Length == 0 ? null : f[2];
        bool priority = f[3] == "1";
        string? pin = f[4].Length == 0 ? null : f[4];
        bool? policy = f[5].Length == 0 ? null : f[5] == "1";
        string? card = f[6].Length == 0 ? null : f[6];

        patient = new Patient(ticket, f[1], phone, priority, pin, policy, card);
        return true;
    }
}
