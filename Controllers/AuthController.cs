using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Al_shifa_pharmacy.data;
using Al_shifa_pharmacy.dtos;
using Al_shifa_pharmacy.models;


namespace Al_shifa_pharmacy.controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly PasswordHasher<User> _hasher = new PasswordHasher<User>();

    public AuthController(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    // Sirf tab chalta hai jab database mein koi user na ho: pehla Admin banane ke liye
    [HttpPost("setup")]
    public async Task<ActionResult> Setup(UserInputDto input)
    {
        if (await _db.Users.AnyAsync())
        {
            return Conflict("setup already done");
        }

        var user = new User { Username = input.Username, Role = "Admin" };
        user.PasswordHash = _hasher.HashPassword(user, input.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return Ok(new { user.Id, user.Username, user.Role });
    }

    [HttpPost("login")]
    public async Task<ActionResult> Login(LoginDto input)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == input.Username);

        if (user == null)
        {
            return Unauthorized("invalid username or password");
        }

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, input.Password);

        if (result == PasswordVerificationResult.Failed)
        {
            return Unauthorized("invalid username or password");
        }

        return Ok(new { token = CreateToken(user), username = user.Username, role = user.Role });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("users")]
    public async Task<ActionResult> CreateUser(UserInputDto input)
    {
        if (input.Role != "Admin" && input.Role != "Cashier")
        {
            return BadRequest("role must be Admin or Cashier");
        }

        if (await _db.Users.AnyAsync(u => u.Username == input.Username))
        {
            return Conflict("username already exists");
        }

        var user = new User { Username = input.Username, Role = input.Role };
        user.PasswordHash = _hasher.HashPassword(user, input.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return Ok(new { user.Id, user.Username, user.Role });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("users")]
    public async Task<ActionResult> GetUsers()
    {
        var users = await _db.Users
            .OrderBy(u => u.Username)
            .Select(u => new { u.Id, u.Username, u.Role })
            .ToListAsync();

        return Ok(users);
    }

    private string CreateToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            }),
            Expires = DateTime.UtcNow.AddHours(8),
            Issuer = _config["Jwt:Issuer"],
            Audience = _config["Jwt:Audience"],
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}