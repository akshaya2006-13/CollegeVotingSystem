using CollegeVotingSystem.API.Data;
using CollegeVotingSystem.API.DTOs;
using CollegeVotingSystem.API.Models;
using System;
using System.Linq;

namespace CollegeVotingSystem.API.Services;

public class AuthService : IAuthService
{
    private readonly VotingDbContext _db;
    private readonly JwtService _jwt;

    public AuthService(VotingDbContext db, JwtService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    // =========================
    // REGISTER (NULL SAFE)
    // =========================
    public User Register(RegisterDto dto)
    {
        if (dto == null)
            throw new ArgumentNullException(nameof(dto), "Register data is required");

        if (string.IsNullOrWhiteSpace(dto.FullName) ||
            string.IsNullOrWhiteSpace(dto.Email) ||
            string.IsNullOrWhiteSpace(dto.Password))
        {
            throw new Exception("Required fields are missing");
        }

        var exists = _db.Users.Any(x => x.Email == dto.Email);

        if (exists)
            throw new Exception("User already exists");

        bool adminExists = _db.Users.Any(x => x.Role == "Admin");

        var user = new User
        {
            FullName = dto.FullName.Trim(),
            Email = dto.Email.Trim(),
            Mobile = dto.Mobile?.Trim() ?? "",
            CollegeId = dto.CollegeId?.Trim() ?? "",
            Password = dto.Password,

            Role = adminExists ? "Student" : "Admin",
            IsApproved = !adminExists,

            CandidateStatus = "None",
            CreatedAt = DateTime.UtcNow
        };

        _db.Users.Add(user);
        _db.SaveChanges();

        return user;
    }

    // =========================
    // LOGIN (NULL SAFE)
    // =========================
    public object Login(LoginDto dto)
    {
        if (dto == null)
            throw new ArgumentNullException(nameof(dto), "Login data is required");

        if (string.IsNullOrWhiteSpace(dto.Email) ||
            string.IsNullOrWhiteSpace(dto.Password))
        {
            throw new Exception("Email and Password are required");
        }

        var user = _db.Users
            .FirstOrDefault(x =>
                x.Email == dto.Email &&
                x.Password == dto.Password);

        if (user == null)
            throw new Exception("Invalid credentials");

        if (!user.IsApproved)
            throw new Exception("User not approved by admin");

        var token = _jwt.GenerateToken(user);

        return new
        {
            token,
            id = user.Id,
            fullName = user.FullName,
            email = user.Email,
            role = user.Role,
            isApproved = user.IsApproved
        };
    }
}