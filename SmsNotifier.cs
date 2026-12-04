/// <summary>Отправка SMS пациенту. Имитация внешнего сервиса.</summary>
public class SmsNotifier
{
    /// <summary>
    /// async Task (а не async void): исключение попадает в задачу и ловится
    /// обычным try/catch вокруг await у вызывающего, а не роняет программу.
    /// </summary>
    public async Task SendAsync(string? phone, string text)
    {
        await Task.Delay(300); // имитация отправки

        if (string.IsNullOrWhiteSpace(phone))
            throw new InvalidOperationException("у пациента не указан телефон");

        Console.WriteLine($"[SMS на {phone}] {text}");
    }
}
