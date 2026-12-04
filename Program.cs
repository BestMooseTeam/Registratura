using Registratura;

var registry = new Registry();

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

    try
    {
        switch (choice)
        {
            case "1":
                registry.Enqueue(priority: false);
                break;
            case "2":
                registry.Enqueue(priority: true);
                break;
            case "3":
                await registry.CallNextAsync();
                break;
            case "4":
                registry.ShowBoard();
                break;
            case "5":
                registry.WhereAmI();
                break;
            case "6":
                registry.Leave();
                break;
            case "0":
                Console.WriteLine("До свидания!");
                return;
            case null:
                return; // поток ввода закрыт
            default:
                Console.WriteLine("Нет такого пункта меню.");
                break;
        }
    }
    catch (QueueException ex)
    {
        Console.WriteLine($"Не получилось: {ex.Message}");
    }
}
