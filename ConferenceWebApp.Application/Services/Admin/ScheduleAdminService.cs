using ConferenceWebApp.Application.DTOs.Admin;
using ConferenceWebApp.Application.DTOs.Schedule;
using ConferenceWebApp.Application.Interfaces.Repositories;
using ConferenceWebApp.Application.Interfaces.Services.Admin;
using ConferenceWebApp.Domain;
using ConferenceWebApp.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace ConferenceWebApp.Application.Services.Admin;

public class ScheduleAdminService(
    IScheduleRepository scheduleRepository,
    ILogger<ScheduleAdminService> logger) : IScheduleAdminService
{
    private readonly IScheduleRepository _scheduleRepository = scheduleRepository;
    private readonly ILogger<ScheduleAdminService> _logger = logger;

    public async Task<List<GroupedScheduleDTO>> GetGroupedScheduleAsync()
    {
        _logger.ScheduleGroupedRequested();

        var schedules = await _scheduleRepository.GetAllAsync();

        return [.. schedules
            .GroupBy(s => s.Date)
            .Select(g => new GroupedScheduleDTO
            {
                Date = g.Key.ToDateTime(TimeOnly.MinValue),
                Events = [.. g.Select(e => new ScheduleDTO
                {
                    Id = e.Id,
                    Time = $"{e.StartingTime:hh\\:mm} - {e.EndingTime:hh\\:mm}",
                    Event = e.Description
                })]
            })];
    }

    public async Task AddScheduleAsync(AdminScheduleDTO dto)
    {
        _logger.ScheduleCreating(dto.Date, dto.Description);

        var schedule = new Schedule
        {
            Id = Guid.NewGuid(),
            Date = dto.Date,
            StartingTime = dto.StartingTime,
            EndingTime = dto.EndingTime,
            Description = dto.Description
        };

        await _scheduleRepository.AddAsync(schedule);

        _logger.ScheduleCreated();
    }

    public async Task<AdminScheduleDTO?> GetScheduleForEditAsync(Guid id)
    {
        _logger.ScheduleEditRequested(id);

        var schedule = await _scheduleRepository.GetByIdAsync(id);

        if (schedule == null)
        {
            _logger.ScheduleNotFound(id);
            return null;
        }

        return new AdminScheduleDTO
        {
            Id = schedule.Id,
            Date = schedule.Date,
            StartingTime = schedule.StartingTime,
            EndingTime = schedule.EndingTime,
            Description = schedule.Description
        };
    }

    public async Task<bool> UpdateScheduleAsync(AdminScheduleDTO dto)
    {
        _logger.ScheduleUpdating(dto.Id);

        var schedule = await _scheduleRepository.GetByIdAsync(dto.Id);

        if (schedule == null)
        {
            _logger.ScheduleNotFound(dto.Id);
            return false;
        }

        schedule.Date = dto.Date;
        schedule.StartingTime = dto.StartingTime;
        schedule.EndingTime = dto.EndingTime;
        schedule.Description = dto.Description;

        await _scheduleRepository.UpdateAsync(schedule);

        _logger.ScheduleUpdated(dto.Id);

        return true;
    }

    public async Task DeleteScheduleAsync(Guid id)
    {
        _logger.ScheduleDeleting(id);

        await _scheduleRepository.DeleteAsync(id);

        _logger.ScheduleDeleted(id);
    }
}