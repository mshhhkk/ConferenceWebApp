using ConferenceWebApp.Application;
using ConferenceWebApp.Application.DTOs.CommiteeDTOs;
using ConferenceWebApp.Application.Interfaces.Repositories;
using ConferenceWebApp.Application.Interfaces.Services;

namespace ConferenceWebApp.Application.Services;

public class CommitteeService(ICommitteRepository committeeRepository) : ICommitteeService
{
    private readonly ICommitteRepository _committeeRepository = committeeRepository;

    public async Task<Result<List<CommitteeDTO>>> GetAllAsync()
    {
        var committees = await _committeeRepository.GetAllAsync();
        var committeeDtos = committees.Select(c => new CommitteeDTO
        {
            FullName = c.FullName,
            Description = c.Description,
            PhotoUrl = c.PhotoUrl,
            IsHead = c.IsHead
        }).ToList();

        return Result<List<CommitteeDTO>>.Success(committeeDtos);
    }
}
