using CollegeVotingSystem.API.Data;
using Microsoft.AspNetCore.Mvc;

namespace CollegeVotingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly VotingDbContext _db;

    public AdminController(VotingDbContext db)
    {
        _db = db;
    }

    [HttpGet("pending-voters")]
    public IActionResult PendingVoters()
    {
        var data = _db.Users
            .Where(x => !x.IsApproved && x.Role == "Student")
            .ToList();

        return Ok(data);
    }

    [HttpPut("approve-voter/{id}")]
    public IActionResult ApproveVoter(int id)
    {
        var user = _db.Users.Find(id);

        if (user == null)
            return NotFound();

        user.IsApproved = true;

        _db.SaveChanges();

        return Ok("Student Approved");
    }

    [HttpDelete("reject-voter/{id}")]
    public IActionResult RejectVoter(int id)
    {
        var user = _db.Users.Find(id);

        if (user == null)
            return NotFound();

        _db.Users.Remove(user);

        _db.SaveChanges();

        return Ok("Student Rejected");
    }

    [HttpGet("pending-candidates")]
    public IActionResult PendingCandidates()
    {
        return Ok(
            _db.Users
            .Where(x => x.CandidateStatus == "Pending")
            .ToList());
    }

    [HttpPut("approve-candidate/{id}")]
    public IActionResult ApproveCandidate(int id)
    {
        var candidate = _db.Users.Find(id);

        if (candidate == null)
            return NotFound();

        candidate.CandidateStatus = "Approved";

        _db.SaveChanges();

        return Ok("Candidate Approved");
    }

    [HttpDelete("reject-candidate/{id}")]
    public IActionResult RejectCandidate(int id)
    {
        var candidate = _db.Users.Find(id);

        if (candidate == null)
            return NotFound();

        candidate.CandidateStatus = "Rejected";

        _db.SaveChanges();

        return Ok("Candidate Rejected");
    }

    [HttpGet("results")]
    public IActionResult Results()
    {
        var result = _db.Votes
            .GroupBy(v => v.CandidateId)
            .Select(g => new
            {
                CandidateId = g.Key,
                CandidateName = _db.Users
                    .First(x => x.Id == g.Key)
                    .FullName,
                Votes = g.Count()
            })
            .OrderByDescending(x => x.Votes)
            .ToList();

        return Ok(result);
    }
}