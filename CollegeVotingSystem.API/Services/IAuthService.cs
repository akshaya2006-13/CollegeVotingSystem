using CollegeVotingSystem.API.DTOs;
using CollegeVotingSystem.API.Models;

namespace CollegeVotingSystem.API.Services;

public interface IAuthService
{
    User Register(RegisterDto dto);
    object Login(LoginDto dto);
}