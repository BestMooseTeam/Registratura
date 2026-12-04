/// <summary>Талона с таким номером нет в очереди.</summary>
public class TicketNotFoundException : Exception
{
    public int Ticket { get; }

    public TicketNotFoundException(int ticket)
        : base($"Талон №{ticket} в очереди не найден.")
    {
        Ticket = ticket;
    }
}
