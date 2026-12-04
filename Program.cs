using Registratura;

var queue = new List<Patient>();
Patient? inOffice = null;
var lastTicket = 0;

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== Регистратура поликлиники ===");
    Console.WriteLine("1 — встать в очередь");
    Console.WriteLine("2 — вызвать следующего");
    Console.WriteLine("3 — табло");
    Console.WriteLine("0 — выход");
    Console.Write("Выбор: ");

    switch (Console.ReadLine())
    {
        case "1":
            Console.Write("Имя: ");
            var name = Console.ReadLine()?.Trim() ?? "";
            var ticket = ++lastTicket; // номер из счётчика, не из queue.Count
            queue.Add(new Patient(ticket, name));
            Console.WriteLine($"Ваш талон: №{ticket}");
            break;

        case "2":
            if (queue.Count == 0)
            {
                Console.WriteLine("Очередь пуста, вызывать некого.");
                break;
            }
            inOffice = queue[0];
            queue.RemoveAt(0);
            Console.WriteLine($"Пациент {inOffice}, пройдите в кабинет.");
            break;

        case "3":
            Console.WriteLine("----- ТАБЛО -----");
            Console.WriteLine(inOffice is null ? "В кабинете: никого" : $"В кабинете: {inOffice}");
            Console.WriteLine(queue.Count == 0 ? "Следующий: очередь пуста" : $"Следующий: {queue[0]}");
            Console.WriteLine($"Всего ждут: {queue.Count}");
            Console.WriteLine("-----------------");
            break;

        case "0":
            Console.WriteLine("До свидания!");
            return;

        case null:
            return;

        default:
            Console.WriteLine("Нет такого пункта меню.");
            break;
    }
}
