/// <summary>Попытка вызвать пациента, когда очередь пуста.</summary>
public class EmptyQueueException : Exception
{
    public EmptyQueueException()
        : base("Очередь пуста, вызывать некого.")
    {
    }
}
