namespace Registratura;

/// <summary>Электронная очередь: список ожидающих и тот, кто сейчас в кабинете.</summary>
public class Registry
{
    private readonly List<Patient> _queue = new();
    private Patient? _inOffice;
    private int _lastTicket;

    /// <summary>Поставить нового пациента в очередь. priority — льготники идут в начало.</summary>
    public void Enqueue(bool priority)
    {
        Console.Write("Имя: ");
        var name = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(name))
            throw new QueueException("имя не может быть пустым.");

        Console.Write("Телефон (Enter — пропустить): ");
        var phone = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(phone))
            phone = null;

        var ticket = ++_lastTicket;
        var patient = new Patient(ticket, name, phone, priority);

        if (priority)
            _queue.Insert(0, patient); // без очереди — в начало
        else
            _queue.Add(patient);

        Console.WriteLine($"Ваш талон: №{ticket}. {(priority ? "Вы поставлены без очереди." : "")}".TrimEnd());
    }

    /// <summary>Вызвать следующего пациента в кабинет.</summary>
    public async Task CallNextAsync()
    {
        if (_queue.Count == 0)
            throw new QueueException("очередь пуста, вызывать некого.");

        var next = _queue[0];
        _queue.RemoveAt(0);

        Console.WriteLine($"Вызываю: {next}...");
        await Task.Delay(1000); // объявление по громкой связи

        _inOffice = next;
        Console.WriteLine($"Пациент №{next.Ticket} ({next.Name}), пройдите в кабинет.");
    }

    /// <summary>Табло: кто в кабинете и кто следующий.</summary>
    public void ShowBoard()
    {
        Console.WriteLine("----- ТАБЛО -----");
        Console.WriteLine(_inOffice is null
            ? "В кабинете: никого"
            : $"В кабинете: №{_inOffice.Ticket} — {_inOffice.Name}");

        Console.WriteLine(_queue.Count == 0
            ? "Следующий: очередь пуста"
            : $"Следующий: №{_queue[0].Ticket} — {_queue[0].Name}");

        Console.WriteLine($"Всего ждут: {_queue.Count}");
        Console.WriteLine("-----------------");
    }

    /// <summary>Показать позицию пациента по номеру талона.</summary>
    public void WhereAmI()
    {
        var ticket = AskTicket();
        var index = _queue.FindIndex(p => p.Ticket == ticket);
        if (index < 0)
            throw new QueueException($"талон №{ticket} в очереди не найден.");

        Console.WriteLine($"Талон №{ticket}: перед вами {index} чел., вы {index + 1}-й в очереди.");
    }

    /// <summary>Убрать пациента из очереди по номеру талона.</summary>
    public void Leave()
    {
        var ticket = AskTicket();
        var index = _queue.FindIndex(p => p.Ticket == ticket);
        if (index < 0)
            throw new QueueException($"талон №{ticket} в очереди не найден.");

        _queue.RemoveAt(index);
        Console.WriteLine($"Талон №{ticket} убран из очереди.");
    }

    private static int AskTicket()
    {
        Console.Write("Номер талона: ");
        var input = Console.ReadLine();
        if (!int.TryParse(input, out var ticket))
            throw new QueueException("номер талона должен быть числом.");
        return ticket;
    }
}
