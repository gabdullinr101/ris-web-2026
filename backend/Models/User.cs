namespace backend.Models;

// Пользователь системы: администратор ресепшн, тренер или управляющий клуба.
public class User
{
    public int Id { get; set; }

    public string Login { get; set; } = "";

    public string FullName { get; set; } = "";

    // Ссылка (FK) на справочник roles
    public int RoleId { get; set; }
    public Role? Role { get; set; }

    // Hash пароля. Заполняется в ЛР11, открытый пароль не хранится.
    public string? PasswordHash { get; set; }
}
