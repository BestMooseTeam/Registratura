/// <summary>Гражданина с таким ПИН нет в госреестре.</summary>
public class CitizenNotFoundException : Exception
{
    public string Pin { get; }

    public CitizenNotFoundException(string pin)
        : base($"Гражданин с ПИН {pin} в госреестре не найден.")
    {
        Pin = pin;
    }
}
