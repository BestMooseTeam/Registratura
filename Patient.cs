/// <summary>Пациент в электронной очереди регистратуры.</summary>
public class Patient
{
    public int Ticket { get; }
    public string Name { get; }
    public string? Phone { get; }
    public bool Priority { get; }

    // Заполняются при регистрации через госреестр (пункт 7); иначе null.
    public string? Pin { get; }
    public bool? Policy { get; }
    public string? CardNumber { get; }

    public Patient(int ticket, string name, string? phone, bool priority,
        string? pin = null, bool? policy = null, string? cardNumber = null)
    {
        Ticket = ticket;
        Name = name;
        Phone = phone;
        Priority = priority;
        Pin = pin;
        Policy = policy;
        CardNumber = cardNumber;
    }

    public override string ToString()
    {
        var phone = string.IsNullOrWhiteSpace(Phone) ? "телефон не указан" : Phone;
        var mark = Priority ? " [без очереди]" : "";
        var extra = "";
        if (Pin is not null)
        {
            var policy = Policy == true ? "полис есть" : "без полиса";
            extra = $", {policy}, карта {CardNumber}";
        }
        return $"№{Ticket} — {Name} ({phone}){extra}{mark}";
    }
}
