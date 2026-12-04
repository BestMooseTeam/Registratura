/// <summary>Госреестр не ответил на запрос.</summary>
public class GosReestrUnavailableException : Exception
{
    public GosReestrUnavailableException()
        : base("Госреестр не отвечает.")
    {
    }
}
