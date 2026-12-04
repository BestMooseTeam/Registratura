var reg = new Registratura();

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
    Console.WriteLine("0 — выход");
    Console.Write("Выбор: ");

    var choice = Console.ReadLine();
    if (choice is null or "0")
    {
        Console.WriteLine("До свидания!");
        break;
    }

    try
    {
        switch (choice)
        {
            case "1":
                Register(priority: false);
                break;
            case "2":
                Register(priority: true);
                break;
            case "3":
                var called = reg.CallNext();
                Console.WriteLine($"Пациент №{called.Ticket} ({called.Name}), пройдите в кабинет.");
                break;
            case "4":
                // табло и так покажется в finally
                break;
            case "5":
                var posTicket = AskTicket();
                var pos = reg.GetPosition(posTicket);
                Console.WriteLine($"Талон №{posTicket}: перед вами {pos - 1} чел., вы {pos}-й в очереди.");
                break;
            case "6":
                var left = reg.Leave(AskTicket());
                Console.WriteLine($"Талон №{left.Ticket} убран из очереди.");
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
    catch (Exception ex) // всегда последним, иначе CS0160
    {
        Console.WriteLine($"Что-то пошло не так: {ex.Message}");
    }
    finally
    {
        ShowBoard();
    }
}

// Поставить пациента в очередь: имя, телефон (Enter — пропустить), приоритет.
void Register(bool priority)
{
    Console.Write("Имя: ");
    var name = Console.ReadLine();

    Console.Write("Телефон (Enter — пропустить): ");
    var phone = Console.ReadLine();

    var patient = reg.Enqueue(name ?? "", phone, priority);
    Console.WriteLine($"Ваш талон: №{patient.Ticket}. {(priority ? "Вы поставлены без очереди." : "")}".TrimEnd());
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
