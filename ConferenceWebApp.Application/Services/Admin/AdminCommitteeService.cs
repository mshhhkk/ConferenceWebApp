using ConferenceWebApp.Application.DTOs.Admin;
using ConferenceWebApp.Application.Interfaces.Repositories;
using ConferenceWebApp.Application.Interfaces.Services.Admin;
using ConferenceWebApp.Domain;
using ConferenceWebApp.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace ConferenceWebApp.Application.Services.Admin;
public class AdminCommitteeService(
    ICommitteRepository committeeRepository,
    ILogger<AdminCommitteeService> logger) : IAdminCommitteeService
{
    private readonly ICommitteRepository _committeeRepository = committeeRepository;
    private readonly ILogger<AdminCommitteeService> _logger = logger;

    public async Task<List<AdminCommitteeDTO>> GetAllCommitteesAsync()
    {
        _logger.CommitteesRequested();

        try
        {
            var committees = await _committeeRepository.GetAllAsync();

            var result = committees
                .Select(c => new AdminCommitteeDTO
                {
                    Id = c.Id,
                    FullName = c.FullName,
                    Description = c.Description,
                    PhotoUrl = c.PhotoUrl,
                    IsHead = c.IsHead
                })
                .ToList();

            _logger.CommitteesLoaded(result.Count);

            return result;
        }
        catch (Exception ex)
        {
            _logger.CommitteesLoadFailed(ex);
            throw;
        }
    }

    public async Task<AdminCommitteeDTO?> GetCommitteeByIdAsync(Guid id)
    {
        _logger.CommitteeRequested(id);

        try
        {
            var c = await _committeeRepository.GetByIdAsync(id);

            if (c == null)
            {
                _logger.CommitteeNotFound(id);
                return null;
            }

            return new AdminCommitteeDTO
            {
                Id = c.Id,
                FullName = c.FullName,
                Description = c.Description,
                PhotoUrl = c.PhotoUrl,
                IsHead = c.IsHead
            };
        }
        catch (Exception ex)
        {
            _logger.CommitteeLoadFailed(ex, id);
            throw;
        }
    }

    public async Task AddCommitteeAsync(AdminCommitteeDTO dto, IFormFile? photo)
    {
        _logger.CommitteeCreating(dto?.FullName);

        try
        {
            var newCommittee = new Committee
            {
                Id = Guid.NewGuid(),
                FullName = dto!.FullName,
                Description = dto.Description,
                IsHead = dto.IsHead,
                PhotoUrl = photo != null
                    ? await CommitteePhotoAsync(photo)
                    : string.Empty
            };

            await _committeeRepository.AddAsync(newCommittee);

            _logger.CommitteeCreated(newCommittee.Id);
        }
        catch (Exception ex)
        {
            _logger.CommitteeCreateFailed(ex, dto?.FullName);
            throw;
        }
    }

    public async Task<bool> EditCommitteeAsync(AdminCommitteeDTO dto, IFormFile? photo)
    {
        _logger.CommitteeUpdating(dto.Id);

        try
        {
            var committee = await _committeeRepository.GetByIdAsync(dto.Id);

            if (committee == null)
            {
                _logger.CommitteeUpdateNotFound(dto.Id);
                return false;
            }

            committee.FullName = dto.FullName;
            committee.Description = dto.Description;
            committee.IsHead = dto.IsHead;

            if (photo != null)
            {
                committee.PhotoUrl = await CommitteePhotoAsync(photo);
            }

            await _committeeRepository.UpdateAsync(committee);

            _logger.CommitteeUpdated(dto.Id);

            return true;
        }
        catch (Exception ex)
        {
            _logger.CommitteeUpdateFailed(ex, dto.Id);
            throw;
        }
    }

    public async Task DeleteCommitteeAsync(Guid id)
    {
        _logger.CommitteeDeleting(id);

        try
        {
            await _committeeRepository.DeleteAsync(id);

            _logger.CommitteeDeleted(id);
        }
        catch (Exception ex)
        {
            _logger.CommitteeDeleteFailed(ex, id);
            throw;
        }
    }

    private async Task<string> CommitteePhotoAsync(IFormFile photo)
    {
        _logger.CommitteePhotoSaving(
            photo.FileName,
            photo.Length);

        try
        {
            if (photo == null || photo.Length == 0)
            {
                _logger.CommitteePhotoEmpty();
                return "/committee/defaultUserPhoto.png";
            }

            var fileName =
                $"{Guid.NewGuid()}{Path.GetExtension(photo.FileName)}";

            var dir = Path.Combine("wwwroot", "committee");

            Directory.CreateDirectory(dir);

            var filePath = Path.Combine(dir, fileName);

            await using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await photo.CopyToAsync(stream);
            }

            var url = $"/committee/{fileName}";

            _logger.CommitteePhotoSaved(
                filePath,
                url);

            return url;
        }
        catch (Exception ex)
        {
            _logger.CommitteePhotoSaveFailed(ex);
            throw;
        }
    }
}
