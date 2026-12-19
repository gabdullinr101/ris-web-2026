using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/users")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;

    public UsersController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/users/trainers - тренеры для выбора при назначении. Только тем, кто назначает.
    [HttpGet("trainers")]
    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.Manager)]
    [ProducesResponseType(typeof(IReadOnlyList<UserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<UserResponse>>> Trainers()
    {
        var trainers = await _db.Users.AsNoTracking()
            .Where(u => u.RoleId == UserRoles.TrainerId)
            .OrderBy(u => u.FullName)
            .Select(u => new UserResponse
            {
                Id = u.Id,
                Login = u.Login,
                FullName = u.FullName,
                Role = u.Role != null ? u.Role.Code : UserRoles.Trainer,
            })
            .ToListAsync();
        return Ok(trainers);
    }
}
