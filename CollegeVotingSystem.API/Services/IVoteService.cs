using CollegeVotingSystem.API.DTOs;
using CollegeVotingSystem.API.Models;

namespace CollegeVotingSystem.API.Services
{
    public interface IVoteService
    {
        Task<List<User>> GetApprovedCandidatesAsync();

        Task<bool> SubmitVoteAsync(VoteDto dto);
    }
}