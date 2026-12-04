/// <summary>ФОМС: по ПИН отвечает, есть ли полис ОМС. Запрос «идёт» 1 с.</summary>
public class Foms
{
    private readonly HashSet<string> _withoutPolicy = new()
    {
        "12507200350456",
        "20211198500789",
    };

    public async Task<bool> HasPolicyAsync(string pin)
    {
        await Task.Delay(1000);
        return !_withoutPolicy.Contains(pin);
    }
}
