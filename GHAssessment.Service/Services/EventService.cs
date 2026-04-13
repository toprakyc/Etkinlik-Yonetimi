using GHAssessment.Core.Entities;
using GHAssessment.Core.Repositories;
using GHAssessment.Core.Services;
using GHAssessment.Core.UnitOfWorks;
using Microsoft.EntityFrameworkCore;

namespace GHAssessment.Service.Services;

public class EventService : Service<Event>, IEventService
{
    private readonly IGenericRepository<Event> _repository;
    public EventService(IGenericRepository<Event> repository, IUnitOfWork unitOfWork) : base(repository, unitOfWork)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Event>> GetAllEventsAsync()
    {
        return await _repository.GetAll().OrderByDescending(x => x.Date).ToListAsync();
    }

    public async Task<Event> GetEventWithParticipantsAsync(int eventId)
    {
        return (await _repository.GetAll()
            .Include(x => x.Participants)
            .FirstOrDefaultAsync(x => x.Id == eventId))!;
    }
}
