using backend.Auth;
using backend.Dtos;

namespace backend.Services;

// Что умеет сервис записей. Контроллер знает только этот интерфейс.
// Кто выполняет действие - CurrentUser из cookie входа (ЛР11). Права проверяются здесь, на сервере.
public interface IBookingService
{
    Task<IReadOnlyList<BookingResponse>> GetAllAsync(CurrentUser user);

    Task<ServiceResult<BookingResponse>> GetByIdAsync(int id, CurrentUser user);

    Task<ServiceResult<BookingResponse>> CreateAsync(CreateBookingRequest request, CurrentUser user);

    Task<ServiceResult<BookingResponse>> AssignAsync(int id, int assigneeUserId, CurrentUser user);

    Task<ServiceResult<BookingResponse>> ChangeStatusAsync(int id, string status, CurrentUser user);
}
