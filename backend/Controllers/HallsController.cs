using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/halls")]
[Produces("application/json")]
public class HallsController : ControllerBase
{
    private readonly AppDbContext _db;

    public HallsController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/halls - справочник залов для выпадающего списка и фильтра на клиенте.
    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(IReadOnlyList<Hall>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<Hall>>> GetAll()
    {
        var halls = await _db.Halls.AsNoTracking()
            .OrderBy(h => h.Id)
            .ToListAsync();
        return Ok(halls);
    }
}
