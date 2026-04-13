using GHAssessment.Core.Entities;
namespace GHAssessment.Core.Services;

public interface IEventService : IService<Event>
{
    Task<Event> GetEventWithParticipantsAsync(int eventId);
    Task<IEnumerable<Event>> GetAllEventsAsync();
}
