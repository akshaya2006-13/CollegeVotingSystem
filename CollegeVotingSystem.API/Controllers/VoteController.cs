using CollegeVotingSystem.API.Data;
using CollegeVotingSystem.API.DTOs;
using CollegeVotingSystem.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace CollegeVotingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VoteController : ControllerBase
{
    private readonly VotingDbContext _db;

    public VoteController(VotingDbContext db)
    {
        _db = db;
    }

    [HttpGet("candidates")]
    public IActionResult Candidates()
    {
        var candidates = _db.Users
            .Where(x => x.CandidateStatus == "Approved")
            .Select(x => new
            {
                x.Id,
                x.FullName,
                x.CollegeId
            })
            .ToList();

        return Ok(candidates);
    }

    [HttpPost("submit")]
    public IActionResult Submit(VoteDto dto)
    {
        var voter = _db.Users.FirstOrDefault(x => x.Id == dto.VoterId);

        if (voter == null)
            return NotFound("Voter not found");

        if (!voter.IsApproved)
            return BadRequest("Voter not approved");

        bool alreadyVoted =
            _db.Votes.Any(x => x.VoterId == dto.VoterId);

        if (alreadyVoted)
            return BadRequest("You already voted");

        var vote = new Vote
        {
            VoterId = dto.VoterId,
            CandidateId = dto.CandidateId
        };

        _db.Votes.Add(vote);

        _db.SaveChanges();

        return Ok("Vote submitted successfully");
    }
}