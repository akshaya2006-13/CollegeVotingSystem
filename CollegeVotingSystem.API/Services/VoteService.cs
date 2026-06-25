using Microsoft.EntityFrameworkCore;
using CollegeVotingSystem.API.Data;
using CollegeVotingSystem.API.DTOs;
using CollegeVotingSystem.API.Models;

namespace CollegeVotingSystem.API.Services
{
    public class VoteService : IVoteService
    {
        private readonly VotingDbContext _context;

        public VoteService(VotingDbContext context)
        {
            _context = context;
        }

        public async Task<List<User>> GetApprovedCandidatesAsync()
        {
            return await _context.Users
                .Where(x => x.CandidateStatus == "Approved")
                .ToListAsync();
        }

        public async Task<bool> SubmitVoteAsync(VoteDto dto)
        {
            bool alreadyVoted =
                await _context.Votes
                .AnyAsync(v => v.VoterId == dto.VoterId);

            if (alreadyVoted)
                return false;

            var vote = new Vote
            {
                VoterId = dto.VoterId,
                CandidateId = dto.CandidateId,
                VotedAt = DateTime.UtcNow
            };

            _context.Votes.Add(vote);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}