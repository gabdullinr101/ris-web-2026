namespace backend.Models;

// Справочник статусов записи на тренировку (таблица statuses).
public class BookingStatus
{
    public int Id { get; set; }

    public string Code { get; set; } = "";

    public string Name { get; set; } = "";
}
