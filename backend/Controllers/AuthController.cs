using System.Security.Claims;
using backend.Auth;
using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly ILogger<AuthController> _logger;

    public AuthController(AppDbContext db, IPasswordHasher<User> passwordHasher, ILogger<AuthController> logger)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    // POST /api/auth/login - проверить логин и пароль, поставить cookie входа.
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserResponse>> Login([FromBody] LoginRequest request)
    {
        var user = await _db.Users.AsNoTracking()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Login == request.Login.Trim());

        // Пароль сравнивается с hash библиотекой ASP.NET Identity, открытого пароля в базе нет
        var passwordOk = user?.PasswordHash != null &&
            _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password)
                != PasswordVerificationResult.Failed;

        if (user == null || !passwordOk)
        {
            // Не уточняем, что именно неверно - логин или пароль. Пароль в лог не пишем.
            _logger.LogWarning("Login failed; login={Login}", request.Login);
            return Problem(statusCode: StatusCodes.Status401Unauthorized,
                title: "Неверный логин или пароль");
        }

        var roleCode = user.Role?.Code ?? UserRoles.FromId(user.RoleId);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Login),
            new(ClaimTypes.Role, roleCode),
            new("full_name", user.FullName),
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        return Ok(UserResponse.From(user));
    }

    // POST /api/auth/logout - удалить cookie входа.
    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok(new { message = "Вы вышли из системы" });
    }

    // GET /api/auth/me - кто вошёл (читается из claims cookie без лишнего SQL-запроса). Без входа - 401.
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserResponse>> Me()
    {
        var current = CurrentUser.From(User);
        var login = User.FindFirstValue(ClaimTypes.Name);
        var fullName = User.FindFirstValue("full_name");
        if (login != null && fullName != null)
        {
            return Ok(new UserResponse
            {
                Id = current.Id,
                Login = login,
                FullName = fullName,
                Role = current.Role,
            });
        }

        // Резервный вариант для старых cookie без claim full_name
        var user = await _db.Users.AsNoTracking()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == current.Id);
        if (user == null)
        {
            return Unauthorized();
        }
        return Ok(UserResponse.From(user));
    }
}
