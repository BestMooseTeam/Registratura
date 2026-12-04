/// <summary>
/// Электронная очередь регистратуры: список ожидающих и тот, кто сейчас в кабинете.
/// Класс только хранит данные и бросает исключения; весь ввод-вывод — в Program.cs.
/// </summary>
public class Registratura
{
    private readonly List<Patient> _queue = new();
    private Patient? _inOffice;
    private int _lastTicket;

    // Внешние сервисы передаются через конструктор.
    private readonly GosReestr _gosReestr;
    private readonly Foms _foms;
    private readonly Archive _archive;

    public Registratura(GosReestr gosReestr, Foms foms, Archive archive)
    {
        _gosReestr = gosReestr;
        _foms = foms;
        _archive = archive;
    }

    /// <summary>Сколько пациентов сейчас ждут в очереди.</summary>
    public int Count() => _queue.Count;

    /// <summary>Кто сейчас в кабинете (или null).</summary>
    public Patient? InOffice => _inOffice;

    /// <summary>Кто следующий на вызов (или null, если очередь пуста).</summary>
    public Patient? Next() => _queue.Count > 0 ? _queue[0] : null;

    /// <summary>Очередь ожидающих только для чтения — чтобы сохранить её в файл.</summary>
    public IReadOnlyList<Patient> Waiting => _queue;

    /// <summary>Восстановить очередь из сохранённого списка (при старте программы).</summary>
    public void Restore(IEnumerable<Patient> patients)
    {
        _queue.Clear();
        _queue.AddRange(patients);
        // Счётчик талонов продолжаем с самого большого номера, чтобы не выдать дубль
        _lastTicket = _queue.Count > 0 ? _queue.Max(p => p.Ticket) : 0;
    }

    /// <summary>
    /// Поставить нового пациента в очередь.
    /// priority — льготники (ветераны, беременные, с ребёнком до года) идут в начало.
    /// </summary>
    public Patient Enqueue(string name, string? phone, bool priority,
        string? pin = null, bool? policy = null, string? cardNumber = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя не может быть пустым.", nameof(name));

        var ticket = ++_lastTicket; // номер из счётчика, не из _queue.Count
        var patient = new Patient(ticket, name.Trim(),
            string.IsNullOrWhiteSpace(phone) ? null : phone.Trim(), priority,
            pin, policy, cardNumber);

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

    /// <summary>
    /// Убрать всех, кто подходит под условие, и вернуть их число.
    /// Внутри List.RemoveAll — удаление многих за один проход без багов с индексами.
    /// </summary>
    public int RemoveAll(Func<Patient, bool> predicate) =>
        _queue.RemoveAll(p => predicate(p));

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

    /// <summary>
    /// Регистрация по ПИН: тянем ФИО из госреестра, полис из ФОМС, номер карты из архива,
    /// затем ставим в очередь. Решение по «не найден»: сначала спрашиваем госреестр (1,5 с),
    /// и только если гражданин есть — дёргаем ФОМС и архив параллельно (ещё 2 с) ≈ 3,5 с.
    /// Так при отсутствии ПИН не делаем двух лишних запросов.
    /// </summary>
    public async Task<Patient> RegisterAsync(string pin, string? phone)
    {
        if (pin is null || pin.Length != 14 || !pin.All(char.IsDigit))
            throw new FormatException("ПИН должен состоять ровно из 14 цифр.");

        // 1) Госреестр: есть ли такой гражданин. Здесь же «всплывёт» недоступность реестра.
        var citizen = await _gosReestr.FindAsync(pin);
        if (citizen is null)
            throw new CitizenNotFoundException(pin);

        // 2) ФОМС и архив независимы — запускаем параллельно и ждём оба.
        var policyTask = _foms.HasPolicyAsync(pin);
        var cardTask = _archive.GetCardNumberAsync(pin);
        await Task.WhenAll(policyTask, cardTask);

        var policy = await policyTask; // берём результат через await, не через .Result
        var card = await cardTask;

        return Enqueue(citizen.Name, phone, priority: false, pin, policy, card);
    }
}
