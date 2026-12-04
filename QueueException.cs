namespace Registratura;

/// <summary>Ошибка работы с очередью (пустая очередь, неизвестный талон и т. п.).</summary>
public class QueueException : Exception
{
    public QueueException(string message) : base(message) { }
}
