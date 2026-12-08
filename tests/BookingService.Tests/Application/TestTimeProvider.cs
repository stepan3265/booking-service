namespace BookingService.Tests.Application;

/// <summary>Часы, которыми тест управляет сам: можно «перемотать» время вперёд.</summary>
public class TestTimeProvider(DateTimeOffset now) : TimeProvider
{
    public DateTimeOffset Now { get; set; } = now;

    public override DateTimeOffset GetUtcNow() => Now;

    public void Advance(TimeSpan by) => Now += by;
}
