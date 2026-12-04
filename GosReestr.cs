/// <summary>Госреестр: по ПИН возвращает ФИО и дату рождения. Запрос «идёт» 1,5 с.</summary>
public class GosReestr
{
    private readonly List<Citizen> _citizens = new()
    {
        new("21203199850123", "Айбек Осмонов",     new DateOnly(1998, 3, 12)),
        new("12507200350456", "Нургуль Асанова",   new DateOnly(2003, 7, 25)),
        new("20211198500789", "Тимур Садыков",     new DateOnly(1985, 11, 2)),
        new("13001200150321", "Айгуль Бекова",     new DateOnly(2001, 1, 30)),
        new("21409200650654", "Эрлан Жумабеков",   new DateOnly(2006, 9, 14)),
    };

    public async Task<Citizen?> FindAsync(string pin)
    {
        await Task.Delay(1500);

        if (pin == "20101200000000") // тестовый ПИН: реестр «упал»
            throw new GosReestrUnavailableException();

        return _citizens.FirstOrDefault(c => c.Pin == pin);
    }
}
