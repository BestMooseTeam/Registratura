// Сервисы передаём в регистратуру через конструктор.
var gosReestr = new GosReestr();
var foms = new Foms();
var archive = new Archive();
var reg = new Registratura(gosReestr, foms, archive);
var sms = new SmsNotifier();

// Восстанавливаем очередь с прошлого запуска (если файла нет — начнём с пустой).
reg.Restore(await QueueStorage.LoadAsync());
if (reg.Count() > 0)
    Console.WriteLine($"Загружена сохранённая очередь: {reg.Count()} чел.");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== Регистратура поликлиники ===");
    Console.WriteLine("1 — встать в очередь");
    Console.WriteLine("2 — встать без очереди (ветераны, беременные, с ребёнком до года)");
    Console.WriteLine("3 — вызвать следующего");
    Console.WriteLine("4 — табло");
    Console.WriteLine("5 — где я в очереди");
    Console.WriteLine("6 — уйти из очереди");
    Console.WriteLine("7 — регистрация по ПИН (госреестр + ФОМС + архив)");
    Console.WriteLine("8 — демонстрация async: последовательно vs параллельно");
    Console.WriteLine("9 — оповестить очередь по SMS");
    Console.WriteLine("0 — выход");
    Console.Write("Выбор: ");

    var choice = Console.ReadLine();
    if (choice is null or "0")
    {
        await QueueStorage.SaveAsync(reg.Waiting); // сохраняем очередь на выход
        Console.WriteLine("До свидания!");
        break;
    }

    var changed = false; // менялась ли очередь — тогда сохраним файл

    try
    {
        switch (choice)
        {
            case "1":
                Register(priority: false);
                changed = true;
                break;
            case "2":
                Register(priority: true);
                changed = true;
                break;
            case "3":
                var called = reg.CallNext();
                Console.WriteLine($"Пациент №{called.Ticket} ({called.Name}), пройдите в кабинет.");
                changed = true;
                break;
            case "4":
                break; // табло покажется в finally
            case "5":
                var posTicket = AskTicket();
                var pos = reg.GetPosition(posTicket);
                Console.WriteLine($"Талон №{posTicket}: перед вами {pos - 1} чел., вы {pos}-й в очереди.");
                break;
            case "6":
                var left = reg.Leave(AskTicket());
                Console.WriteLine($"Талон №{left.Ticket} убран из очереди.");
                changed = true;
                break;
            case "7":
                await RegisterByPin();
                changed = true;
                break;
            case "8":
                await DemoAsync();
                break;
            case "9":
                changed = await NotifyQueueAsync();
                break;
            default:
                Console.WriteLine("Нет такого пункта меню.");
                break;
        }
    }
    catch (FormatException ex)
    {
        Console.WriteLine($"Неверный ввод: {ex.Message}");
    }
    catch (TicketNotFoundException ex)
    {
        Console.WriteLine(ex.Message);
    }
    catch (EmptyQueueException ex)
    {
        Console.WriteLine(ex.Message);
    }
    catch (CitizenNotFoundException ex)
    {
        Console.WriteLine(ex.Message);
    }
    catch (GosReestrUnavailableException ex)
    {
        // Решение: без госреестра в очередь не ставим — просим повторить позже.
        Console.WriteLine($"{ex.Message} Попробуйте зарегистрироваться позже.");
    }
    catch (Exception ex) // всегда последним, иначе CS0160
    {
        Console.WriteLine($"Что-то пошло не так: {ex.Message}");
    }
    finally
    {
        ShowBoard();
    }

    if (changed)
        await QueueStorage.SaveAsync(reg.Waiting); // очередь изменилась — пишем в файл
}

// Поставить пациента в очередь вручную: имя, телефон (Enter — пропустить), приоритет.
void Register(bool priority)
{
    Console.Write("Имя: ");
    var name = Console.ReadLine();

    Console.Write("Телефон (Enter — пропустить): ");
    var phone = Console.ReadLine();

    var patient = reg.Enqueue(name ?? "", phone, priority);
    Console.WriteLine($"Ваш талон: №{patient.Ticket}. {(priority ? "Вы поставлены без очереди." : "")}".TrimEnd());
}

// Регистрация по ПИН: запросы к госреестру, ФОМС и архиву.
async Task RegisterByPin()
{
    Console.Write("ПИН (14 цифр): ");
    var pin = Console.ReadLine() ?? "";

    Console.Write("Телефон (Enter — пропустить): ");
    var phone = Console.ReadLine();

    Clock.Restart();
    Clock.Log("Отправляю запросы...");
    var patient = await reg.RegisterAsync(pin, phone);
    Clock.Log("Готово.");

    Console.WriteLine($"Ваш талон: №{patient.Ticket}. {patient.Name}, {patient}");
}

// Демонстрация: одни и те же три запроса последовательно (~4,5 с) и параллельно (~2 с).
async Task DemoAsync()
{
    const string pin = "21203199850123"; // Айбек Осмонов

    Clock.Restart();
    Clock.Log("ПОСЛЕДОВАТЕЛЬНО: старт");
    var c1 = await gosReestr.FindAsync(pin);
    Clock.Log($"госреестр: {c1?.Name}");
    var p1 = await foms.HasPolicyAsync(pin);
    Clock.Log($"ФОМС: {(p1 ? "полис есть" : "без полиса")}");
    var card1 = await archive.GetCardNumberAsync(pin);
    Clock.Log($"архив: {card1}");
    Clock.Log("ПОСЛЕДОВАТЕЛЬНО: готово (сумма задержек ≈ 4,5 с)");

    Console.WriteLine();
    Clock.Restart();
    Clock.Log("ПАРАЛЛЕЛЬНО: старт");
    var ct = gosReestr.FindAsync(pin);
    var pt = foms.HasPolicyAsync(pin);
    var cardt = archive.GetCardNumberAsync(pin);
    await Task.WhenAll(ct, pt, cardt);
    Clock.Log($"готово: {(await ct)?.Name}, {((await pt) ? "полис есть" : "без полиса")}, {await cardt} (самый долгий ≈ 2 с)");
}

// Оповестить всю очередь по SMS. Возвращает true, если очередь изменилась.
async Task<bool> NotifyQueueAsync()
{
    if (reg.Count() == 0)
    {
        Console.WriteLine("Очередь пуста, оповещать некого.");
        return false;
    }

    // Обходим КОПИЮ (ToList): рассылка не меняет очередь прямо во время перебора.
    foreach (var p in reg.Waiting.ToList())
    {
        try
        {
            // async Task + await в try: ошибку отправки ловим здесь, программа не падает
            await sms.SendAsync(p.Phone, $"Талон №{p.Ticket}, подойдите к регистратуре");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"№{p.Ticket} ({p.Name}): SMS не доставлено — {ex.Message}");
        }
    }

    // Удаляем всех без телефона одним проходом через RemoveAll — без багов с индексами
    int removed = reg.RemoveAll(p => string.IsNullOrWhiteSpace(p.Phone));
    if (removed > 0)
        Console.WriteLine($"Убрано из очереди (нет телефона для связи): {removed}");

    return removed > 0;
}

// Спросить номер талона. TryParse проверяет ввод; ошибку отдаём как FormatException.
int AskTicket()
{
    Console.Write("Номер талона: ");
    var input = Console.ReadLine();
    if (!int.TryParse(input, out var ticket))
        throw new FormatException("номер талона должен быть целым числом.");
    return ticket;
}

// Табло: кто в кабинете и кто следующий.
void ShowBoard()
{
    Console.WriteLine("----- ТАБЛО -----");
    Console.WriteLine(reg.InOffice is null
        ? "В кабинете: никого"
        : $"В кабинете: №{reg.InOffice.Ticket} — {reg.InOffice.Name}");

    var next = reg.Next();
    Console.WriteLine(next is null
        ? "Следующий: очередь пуста"
        : $"Следующий: №{next.Ticket} — {next.Name}");

    Console.WriteLine($"Всего ждут: {reg.Count()}");
    Console.WriteLine("-----------------");
}
