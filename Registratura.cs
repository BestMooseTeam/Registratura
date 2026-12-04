/// <summary>
/// Электронная очередь регистратуры: список ожидающих и тот, кто сейчас в кабинете.
/// Класс только хранит данные и бросает исключения; весь ввод-вывод — в Program.cs.
/// </summary>
public class Registratura
{
    private readonly List<Patient> _queue = new();
    private Patient? _inOffice;
    private int _lastTicket;

    /// <summary>Сколько пациентов сейчас ждут в очереди.</summary>
    public int Count() => _queue.Count;

    /// <summary>Кто сейчас в кабинете (или null).</summary>
    public Patient? InOffice => _inOffice;

    /// <summary>Кто следующий на вызов (или null, если очередь пуста).</summary>
    public Patient? Next() => _queue.Count > 0 ? _queue[0] : null;

    /// <summary>
    /// Поставить нового пациента в очередь.
    /// priority — льготники (ветераны, беременные, с ребёнком до года) идут в начало.
    /// </summary>
    public Patient Enqueue(string name, string? phone, bool priority)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя не может быть пустым.", nameof(name));

        var ticket = ++_lastTicket; // номер из счётчика, не из _queue.Count
        var patient = new Patient(ticket, name.Trim(), string.IsNullOrWhiteSpace(phone) ? null : phone.Trim(), priority);

        if (priority)
            _queue.Insert(0, patient);
        else
            _queue.Add(patient);

        return patient;
    }

    /// <summary>Вызвать следующего пациента в кабинет. Бросает EmptyQueueException, если очередь пуста.</summary>
    public Patient CallNext()
    {
        if (_queue.Count == 0)
            throw new EmptyQueueException();

        var next = _queue[0];
        _queue.RemoveAt(0);
        _inOffice = next;
        return next;
    }

    /// <summary>
    /// Позиция пациента по номеру талона (1 — первый на вызов).
    /// Бросает TicketNotFoundException, если талона нет.
    /// </summary>
    public int GetPosition(int ticket)
    {
        var index = _queue.FindIndex(p => p.Ticket == ticket);
        if (index < 0)
            throw new TicketNotFoundException(ticket);
        return index + 1;
    }

    /// <summary>Убрать пациента из очереди по номеру талона. Бросает TicketNotFoundException, если талона нет.</summary>
    public Patient Leave(int ticket)
    {
        var index = _queue.FindIndex(p => p.Ticket == ticket);
        if (index < 0)
            throw new TicketNotFoundException(ticket);

        var patient = _queue[index];
        _queue.RemoveAt(index);
        return patient;
    }
}
