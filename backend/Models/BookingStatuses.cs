namespace backend.Models;

// Четыре кода статуса записи. В БД хранятся в справочнике statuses (status_id FK),
// в JSON API по-прежнему отдаются английскими кодами.
public static class BookingStatuses
{
    public const string New = "New";
    public const string InProgress = "InProgress";
    public const string Closed = "Closed";
    public const string Cancelled = "Cancelled";

    public const int NewId = 1;
    public const int InProgressId = 2;
    public const int ClosedId = 3;
    public const int CancelledId = 4;

    public static readonly string[] All = { New, InProgress, Closed, Cancelled };

    public static int? ToId(string code) => code switch
    {
        New => NewId,
        InProgress => InProgressId,
        Closed => ClosedId,
        Cancelled => CancelledId,
        _ => null,
    };

    public static string FromId(int id) => id switch
    {
        NewId => New,
        InProgressId => InProgress,
        ClosedId => Closed,
        CancelledId => Cancelled,
        _ => "",
    };

    // Допустимые переходы из docs/data-model.md
    public static bool CanMove(string from, string to)
    {
        return (from, to) switch
        {
            (New, InProgress) => true,
            (New, Cancelled) => true,
            (InProgress, Closed) => true,
            (InProgress, Cancelled) => true,
            _ => false,
        };
    }
}
