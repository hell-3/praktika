using System.Threading;
using System.Threading.Tasks;
using OddsParser.Models.Entities;

namespace OddsParser.Repositories
{
    public interface IEventRepository
    {
        Task<EventEntity> GetEventByExternalIdAsync(long externalId, CancellationToken cancellationToken = default);
        Task SaveEventAsync(EventEntity eventEntity, CancellationToken cancellationToken = default);
        Task AddErrorAsync(ErrorEntity error, CancellationToken cancellationToken = default);
    }
}