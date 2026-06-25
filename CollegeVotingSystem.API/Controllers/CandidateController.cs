using CollegeVotingSystem.API.Data;
using CollegeVotingSystem.API.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace CollegeVotingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CandidateController : ControllerBase
{
    private readonly VotingDbContext _db;

    public CandidateController(VotingDbContext db)
    {
        _db = db;
    }

    [HttpPost("apply")]
    public IActionResult Apply(CandidateApplyDto dto)
    {
        var student = _db.Users.FirstOrDefault(x => x.Id == dto.UserId);

        if (student == null)
            return NotFound("Student not found");

        if (!student.IsApproved)
            return BadRequest("Student not approved");

        student.CandidateStatus = "Pending";

        _db.SaveChanges();

        return Ok("Candidate application submitted");
    }

    [HttpGet("status/{id}")]
    public IActionResult Status(int id)
    {
        var student = _db.Users.FirstOrDefault(x => x.Id == id);

        if (student == null)
            return NotFound();

        return Ok(student.CandidateStatus);
    }
}