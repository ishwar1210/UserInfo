using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using UserInfo.Data;
using UserInfo.Models;

namespace UserInfo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _db;

        public UserController(AppDbContext db) => _db = db;
        public record SignupRequest(string UserName, string Name, string Email, int Age, DateOnly DOB, string Password);
        public record LoginRequest(string UserNameOrEmail, string Password);
        public record UserResponse(int Id, string UserName, string Name, string Email, int Age, DateOnly DOB);

        [HttpPost("signup")]
        public async Task<IActionResult> Signup([FromBody] SignupRequest req)
        {
            if (req is null) return BadRequest("Request body is required.");
            if (string.IsNullOrWhiteSpace(req.UserName) || string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest("UserName, Email and Password are required.");

            var userNameNorm = req.UserName.Trim().ToLowerInvariant();
            var emailNorm = req.Email.Trim().ToLowerInvariant();

            if (await _db.Users.AnyAsync(u => u.UserName.ToLower() == userNameNorm))
                return Conflict("UserName already exists.");
            if (await _db.Users.AnyAsync(u => u.Email.ToLower() == emailNorm))
                return Conflict("Email already registered.");

            var user = new User
            {
                UserName = req.UserName.Trim(),
                Name = req.Name?.Trim() ?? string.Empty,
                Email = req.Email.Trim(),
                Age = req.Age,
                DOB = req.DOB,
                Password = req.Password 
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            var response = new UserResponse(user.Id, user.UserName, user.Name, user.Email, user.Age, user.DOB);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            if (req is null) return BadRequest("Request body is required.");
            if (string.IsNullOrWhiteSpace(req.UserNameOrEmail) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest("UserName/Email and Password are required.");

            var inputNorm = req.UserNameOrEmail.Trim().ToLowerInvariant();

            var user = await _db.Users.FirstOrDefaultAsync(u =>
                u.UserName.ToLower() == inputNorm || u.Email.ToLower() == inputNorm);

            if (user is null || user.Password != req.Password) return Unauthorized("Invalid credentials.");

            var response = new UserResponse(user.Id, user.UserName, user.Name, user.Email, user.Age, user.DOB);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _db.Users.AsNoTracking()
                .Select(u => new UserResponse(u.Id, u.UserName, u.Name, u.Email, u.Age, u.DOB))
                .ToListAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _db.Users.AsNoTracking()
                .Where(u => u.Id == id)
                .Select(u => new UserResponse(u.Id, u.UserName, u.Name, u.Email, u.Age, u.DOB))
                .FirstOrDefaultAsync();

            if (user is null) return NotFound();
            return Ok(user);
        }
    }
}
