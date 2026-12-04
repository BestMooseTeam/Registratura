/// <summary>Архив: по ПИН выдаёт номер медкарты. Запрос «идёт» 2 с (самый долгий).</summary>
public class Archive
{
    public async Task<string> GetCardNumberAsync(string pin)
    {
        await Task.Delay(2000);
        return "МК-" + pin.Substring(9);
    }
}
