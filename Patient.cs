namespace Registratura;

/// <summary>Пациент в электронной очереди регистратуры.</summary>
public class Patient
{
    public int Ticket { get; }
    public string Name { get; }
    public string? Phone { get; }
    public bool Priority { get; }

    public Patient(int ticket, string name, string? phone, bool priority)
    {
        Ticket = ticket;
        Name = name;
        Phone = phone;
        Priority = priority;
    }

    public override string ToString()
    {
        var phone = string.IsNullOrWhiteSpace(Phone) ? "телефон не указан" : Phone;
        var mark = Priority ? " [без очереди]" : "";
        return $"№{Ticket} — {Name} ({phone}){mark}";
    }
}
