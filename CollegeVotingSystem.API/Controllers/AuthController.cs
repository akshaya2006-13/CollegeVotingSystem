using CollegeVotingSystem.API.Data;
using CollegeVotingSystem.API.DTOs;
using CollegeVotingSystem.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace CollegeVotingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly VotingDbContext _db;

    public AuthController(VotingDbContext db)
    {
        _db = db;
    }

    [HttpPost("register")]
    public IActionResult Register(RegisterDto dto)
    {
        if (_db.Users.Any(x => x.Email == dto.Email))
            return BadRequest("Email already exists");

        if (_db.Users.Any(x => x.CollegeId == dto.CollegeId))
            return BadRequest("College ID already exists");

        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            Mobile = dto.Mobile,
            CollegeId = dto.CollegeId,
            Password = dto.Password,
            Role = "Student",
            IsApproved = false,
            CandidateStatus = "None"
        };

        _db.Users.Add(user);
        _db.SaveChanges();

        return Ok("Registration submitted. Wait for admin approval.");
    }

    [HttpPost("login")]
    public IActionResult Login(LoginDto dto)
    {
        var user = _db.Users.FirstOrDefault(x =>
            x.Email == dto.Email &&
            x.Password == dto.Password);

        if (user == null)
            return Unauthorized("Invalid credentials");

        if (!user.IsApproved && user.Role != "Admin")
            return BadRequest("Account not approved by admin");

        return Ok(user);
    }
}