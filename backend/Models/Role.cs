namespace backend.Models;

// Справочник ролей пользователей (таблица roles).
public class Role
{
    public int Id { get; set; }

    public string Code { get; set; } = "";

    public string Name { get; set; } = "";
}
