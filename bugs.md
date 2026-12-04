# Часть 6. Баги: найти и исправить

Все три бага разобраны на фиче «оповестить очередь по SMS» (пункт меню 9):
рассылка по очереди и удаление тех, у кого нет телефона. Симптомы ниже —
реальные, воспроизведены на .NET 10.

## Баг 1. Изменение коллекции во время foreach

Было:

```csharp
foreach (var p in queue)
    if (string.IsNullOrWhiteSpace(p.Phone))
        queue.Remove(p);   // меняем список, по которому идёт foreach
```

Симптом (падение на второй итерации):

```
InvalidOperationException: Collection was modified; enumeration operation may not execute.
```

`foreach` держит энумератор списка; `Remove` меняет его версию, и следующий
`MoveNext` бросает исключение.

Исправление — обходить **копию**, тогда рассылка не трогает исходную очередь:

```csharp
foreach (var p in reg.Waiting.ToList())
    await sms.SendAsync(p.Phone, ...);
```

## Баг 2. for + RemoveAt «с начала» пропускает элемент

Было (хотели убрать всех без телефона):

```csharp
for (int i = 0; i < queue.Count; i++)
    if (string.IsNullOrWhiteSpace(queue[i].Phone))
        queue.RemoveAt(i);   // после удаления всё сдвинулось влево, а i вырос
```

Симптом: при удалении элемента соседний следующий пропускается. На списке
`[2,2,3,2]` (убираем 2) получаем `2,3` вместо `3`.

Исправления:

- идти **с конца**, чтобы сдвиг не ломал ещё не пройденные индексы:

  ```csharp
  for (int i = queue.Count - 1; i >= 0; i--)
      if (string.IsNullOrWhiteSpace(queue[i].Phone))
          queue.RemoveAt(i);
  ```

- или одним вызовом `RemoveAll` (так и сделано в коде):

  ```csharp
  int removed = reg.RemoveAll(p => string.IsNullOrWhiteSpace(p.Phone));
  ```

На том же списке оба варианта дают `3`.

## Баг 3. async void роняет программу

Было:

```csharp
async void Send(string phone, string text)   // async void
{
    await Task.Delay(300);
    if (string.IsNullOrWhiteSpace(phone))
        throw new InvalidOperationException("нет телефона");
    ...
}

// вызов:
try { Send(p.Phone, "..."); }   // не await — метод void
catch (Exception ex) { ... }     // сюда исключение НЕ попадёт
```

Симптом: `try/catch` вокруг вызова исключение не ловит. Из `async void`
исключение всплывает в `SynchronizationContext` как необработанное и роняет
процесс.

Исправление — `async Task` + `await` в `try`:

```csharp
public async Task SendAsync(string? phone, string text) { ... }

try
{
    await sms.SendAsync(p.Phone, "...");
}
catch (Exception ex)
{
    Console.WriteLine($"№{p.Ticket}: SMS не доставлено — {ex.Message}");
}
```

Теперь исключение из `SendAsync` ловится обычным `try/catch`.

## Проверка (пункт меню 9)

Иван (телефон 111) и Пётр (без телефона):

```
[SMS на 111] Талон №1, подойдите к регистратуре
№2 (Пётр): SMS не доставлено — у пациента не указан телефон
Убрано из очереди (нет телефона для связи): 1
```

Программа не упала: исключение по Петру поймано, он убран из очереди через
`RemoveAll`, Иван остался. `async void` не используется нигде в проекте.
