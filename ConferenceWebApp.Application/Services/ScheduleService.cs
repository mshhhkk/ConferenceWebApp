using ConferenceWebApp.Application.DTOs.Schedule;
using ConferenceWebApp.Application.Interfaces.Repositories;
using ConferenceWebApp.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace ConferenceWebApp.Application.Services;

public class ScheduleService(IScheduleRepository scheduleRepository, ILogger<ScheduleService> logger) : IScheduleService
{
    private readonly IScheduleRepository _scheduleRepository = scheduleRepository;
    private readonly ILogger<ScheduleService> _logger = logger;

    public async Task<List<GroupedScheduleDTO>> GetAllGroupedSchedules()
    {

        var schedules = await _scheduleRepository.GetAllAsync();

        if (schedules == null || schedules.Count == 0)
        {
            return [];
        }

        var grouped = schedules
            .GroupBy(s => s.Date)
            .Select(g => new GroupedScheduleDTO
            {
                Date = g.Key.ToDateTime(TimeOnly.MinValue),
                Events = g.Select(e => new ScheduleDTO
                {
                    Id = e.Id,
                    Time = $"{e.StartingTime:hh\\:mm} - {e.EndingTime:hh\\:mm}",
                    Event = e.Description
                }).ToList()
            }).ToList();

        return grouped;
    }
}
