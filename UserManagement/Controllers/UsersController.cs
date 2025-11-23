using Microsoft.AspNetCore.Mvc;
using UserManagement.Models;
using UserManagement.Services.Interfaces;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    // Dependency Injection Constructor
    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("getusers")]
    public ActionResult<List<User>> GetUsers()
    {
        var users = _userService.GetUsers();
        return Ok(users);
    }

    [HttpGet("getbyid/{id}")]
    public ActionResult<User> GetUser(int id)
    {
        var user = _userService.GetUser(id);
        if (user == null)
            return NotFound();
        return Ok(user);
    }

    [HttpGet("getbyusername/{username}")]
    public ActionResult<User> GetUser(string username)
    {
        var user = _userService.GetUser(username);
        if (user == null)
            return NotFound();
        return Ok(user);
    }

    [HttpPost("register")]
    public ActionResult Register([FromBody] User user)
    {
        var result = _userService.Register(user);
        return CreatedAtAction(nameof(GetUser), new { id = result.Id }, result);
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginDto loginDto)
    {
        // 1. Validasyon
        if (!ModelState.IsValid)
            return BadRequest("Geçersiz veri"); // HTTP 400

        // 2. Business logic
        var result = _userService.Login(loginDto.Username, loginDto.Password);

        // 3. Uygun HTTP response
        if (result)
            return Ok(new { message = "Giriş başarılı" }); // HTTP 200
        else
            return Unauthorized("Kullanıcı adı veya şifre hatalı"); // HTTP 401
    }
}

// Login için DTO
public class LoginDto
{
    public string Username { get; set; }
    public string Password { get; set; }
}
