using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

// Оглавление базы: какие таблицы видит программа и как они устроены.
// Имена таблиц, столбцов, ключей и ограничений заданы явно - те же, что в db/schema.sql (ЛР9).
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<BookingStatus> Statuses => Set<BookingStatus>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Hall> Halls => Set<Hall>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>(role =>
        {
            role.ToTable("roles");
            role.HasKey(r => r.Id).HasName("roles_pkey");
            role.Property(r => r.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            role.Property(r => r.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
            role.Property(r => r.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            role.HasIndex(r => r.Code).IsUnique().HasDatabaseName("roles_code_key");

            role.HasData(
                new Role { Id = UserRoles.AdminId, Code = UserRoles.Admin, Name = "Администратор ресепшн" },
                new Role { Id = UserRoles.TrainerId, Code = UserRoles.Trainer, Name = "Тренер" },
                new Role { Id = UserRoles.ManagerId, Code = UserRoles.Manager, Name = "Управляющий клуба" });
        });

        modelBuilder.Entity<BookingStatus>(status =>
        {
            status.ToTable("statuses");
            status.HasKey(s => s.Id).HasName("statuses_pkey");
            status.Property(s => s.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            status.Property(s => s.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
            status.Property(s => s.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            status.HasIndex(s => s.Code).IsUnique().HasDatabaseName("statuses_code_key");

            status.HasData(
                new BookingStatus { Id = BookingStatuses.NewId, Code = BookingStatuses.New, Name = "Новая" },
                new BookingStatus { Id = BookingStatuses.InProgressId, Code = BookingStatuses.InProgress, Name = "Подтверждена тренером" },
                new BookingStatus { Id = BookingStatuses.ClosedId, Code = BookingStatuses.Closed, Name = "Проведена" },
                new BookingStatus { Id = BookingStatuses.CancelledId, Code = BookingStatuses.Cancelled, Name = "Отменена" });
        });

        modelBuilder.Entity<Hall>(hall =>
        {
            hall.ToTable("halls");
            hall.HasKey(h => h.Id).HasName("halls_pkey");
            hall.Property(h => h.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            hall.Property(h => h.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            hall.HasIndex(h => h.Name).IsUnique().HasDatabaseName("halls_name_key");

            // Справочник залов - те же строки, что в db/seed.sql
            hall.HasData(
                new Hall { Id = 1, Name = "Тренажёрный зал" },
                new Hall { Id = 2, Name = "Зал единоборств" },
                new Hall { Id = 3, Name = "Зал групповых программ" });
        });

        modelBuilder.Entity<User>(user =>
        {
            user.ToTable("users");
            user.HasKey(u => u.Id).HasName("users_pkey");
            user.Property(u => u.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            user.Property(u => u.Login).HasColumnName("login").HasMaxLength(50).IsRequired();
            user.Property(u => u.FullName).HasColumnName("full_name").HasMaxLength(120).IsRequired();
            user.Property(u => u.RoleId).HasColumnName("role_id");
            user.Property(u => u.PasswordHash).HasColumnName("password_hash").HasMaxLength(256);
            user.HasIndex(u => u.Login).IsUnique().HasDatabaseName("users_login_key");
            user.HasIndex(u => u.RoleId).HasDatabaseName("users_role_id_idx");

            user.HasOne(u => u.Role).WithMany()
                .HasForeignKey(u => u.RoleId)
                .HasConstraintName("users_role_id_fkey")
                .OnDelete(DeleteBehavior.Restrict);

            // Учебные учётки (пароль у всех Fitness2026!, см. README). В базе - только hash,
            // посчитанный PasswordHasher из ASP.NET Identity (PBKDF2, соль, 100 000 итераций).
            user.HasData(
                new User
                {
                    Id = 1, Login = "admin", FullName = "Анна Ковалёва", RoleId = UserRoles.AdminId,
                    PasswordHash = "AQAAAAIAAYagAAAAEAw/EGtrNeEt1C9Uo7lWtpUMvIsHVMeTfWUsHnApVx7Mu1EXYmWv0scWDnyEmL4hvA==",
                },
                new User
                {
                    Id = 2, Login = "trainer", FullName = "Илья Соколов", RoleId = UserRoles.TrainerId,
                    PasswordHash = "AQAAAAIAAYagAAAAEDcgI/aryuvEd4XMzMXz53H0v9Duh1xsLmHnVYGb9eYwM7lXFkh3gzPnt3L7vaLy7Q==",
                },
                new User
                {
                    Id = 3, Login = "trainer2", FullName = "Марат Хайруллин", RoleId = UserRoles.TrainerId,
                    PasswordHash = "AQAAAAIAAYagAAAAEO39nFcWqFHojE5/9bd3ciqh887qf639LgbPU2WF+YEnHDl+0XcIg4oCKgDRy6FRQw==",
                },
                new User
                {
                    Id = 4, Login = "manager", FullName = "Ольга Петрова", RoleId = UserRoles.ManagerId,
                    PasswordHash = "AQAAAAIAAYagAAAAEDiJbFxktscOqHrVrk/CWkxC0w2J/l0JxsNBRKdueSBOAMlU6Cjs7mItGbmS61stkQ==",
                });
        });

        modelBuilder.Entity<Booking>(booking =>
        {
            booking.ToTable("bookings", t =>
            {
                t.HasCheckConstraint("bookings_title_check",
                    "char_length(title) BETWEEN 5 AND 80");
                t.HasCheckConstraint("bookings_description_check",
                    "char_length(description) BETWEEN 10 AND 500");
            });
            booking.HasKey(b => b.Id).HasName("bookings_pkey");
            booking.Property(b => b.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            booking.Property(b => b.Number).HasColumnName("number").HasMaxLength(64).IsRequired();
            booking.Property(b => b.Title).HasColumnName("title").HasMaxLength(80).IsRequired();
            booking.Property(b => b.Description).HasColumnName("description").HasMaxLength(500).IsRequired();
            booking.Property(b => b.HallId).HasColumnName("hall_id");
            booking.Property(b => b.StatusId).HasColumnName("status_id").HasDefaultValue(BookingStatuses.NewId);
            booking.Property(b => b.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            booking.Property(b => b.CreatedByUserId).HasColumnName("created_by_user_id");
            booking.Property(b => b.AssigneeUserId).HasColumnName("assignee_user_id");

            booking.HasIndex(b => b.Number).IsUnique().HasDatabaseName("bookings_number_key");
            // зачем: фильтр списка и сводка по статусу
            booking.HasIndex(b => b.StatusId).HasDatabaseName("bookings_status_id_idx");
            // зачем: соединение с залами
            booking.HasIndex(b => b.HallId).HasDatabaseName("bookings_hall_id_idx");
            // зачем: тренер видит только свои записи
            booking.HasIndex(b => b.AssigneeUserId).HasDatabaseName("bookings_assignee_user_id_idx");
            // внешний ключ на создателя: EF всё равно заводит индекс, даём ему понятное имя
            booking.HasIndex(b => b.CreatedByUserId).HasDatabaseName("bookings_created_by_user_id_idx");
            // зачем: сортировка списка по времени создания (ORDER BY created_at DESC)
            booking.HasIndex(b => b.CreatedAt).IsDescending().HasDatabaseName("bookings_created_at_idx");

            booking.HasOne(b => b.Hall).WithMany()
                .HasForeignKey(b => b.HallId)
                .HasConstraintName("bookings_hall_id_fkey")
                .OnDelete(DeleteBehavior.Restrict);
            booking.HasOne(b => b.Status).WithMany()
                .HasForeignKey(b => b.StatusId)
                .HasConstraintName("bookings_status_id_fkey")
                .OnDelete(DeleteBehavior.Restrict);
            booking.HasOne(b => b.CreatedByUser).WithMany()
                .HasForeignKey(b => b.CreatedByUserId)
                .HasConstraintName("bookings_created_by_user_id_fkey")
                .OnDelete(DeleteBehavior.Restrict);
            booking.HasOne(b => b.AssigneeUser).WithMany()
                .HasForeignKey(b => b.AssigneeUserId)
                .HasConstraintName("bookings_assignee_user_id_fkey")
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
