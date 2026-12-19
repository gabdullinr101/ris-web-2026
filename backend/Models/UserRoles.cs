namespace backend.Models;

public static class UserRoles
{
    public const string Admin = "Admin";
    public const string Trainer = "Trainer";
    public const string Manager = "Manager";

    public const int AdminId = 1;
    public const int TrainerId = 2;
    public const int ManagerId = 3;

    public static string FromId(int id) => id switch
    {
        AdminId => Admin,
        TrainerId => Trainer,
        ManagerId => Manager,
        _ => "",
    };
}
