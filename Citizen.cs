/// <summary>Запись о гражданине в госреестре.</summary>
public class Citizen
{
    public string Pin { get; }
    public string Name { get; }
    public DateOnly BirthDate { get; }

    public Citizen(string pin, string name, DateOnly birthDate)
    {
        Pin = pin;
        Name = name;
        BirthDate = birthDate;
    }
}
