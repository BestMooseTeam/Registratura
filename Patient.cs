namespace Registratura;

/// <summary>Пациент в электронной очереди регистратуры.</summary>
public class Patient
{
    public int Ticket { get; }
    public string Name { get; }

    public Patient(int ticket, string name)
    {
        Ticket = ticket;
        Name = name;
    }

    public override string ToString() => $"№{Ticket} — {Name}";
}
