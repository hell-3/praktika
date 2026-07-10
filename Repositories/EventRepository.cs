using Microsoft.EntityFrameworkCore;
using OddsParser.Data;
using OddsParser.Models.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace OddsParser.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;

        public EventRepository(IDbContextFactory<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<EventEntity> GetEventByExternalIdAsync(long externalId, CancellationToken cancellationToken)
        {
            await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

            return await context.Events
                .Include(e => e.Markets)
                    .ThenInclude(m => m.Selections)
                .Include(e => e.Competitors)
                .FirstOrDefaultAsync(e => e.ExternalId == externalId, cancellationToken);
        }

        public async Task SaveEventAsync(EventEntity eventEntity, CancellationToken cancellationToken)
        {
            try
            {
                await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

                var existing = await context.Events
                    .FirstOrDefaultAsync(e => e.ExternalId == eventEntity.ExternalId, cancellationToken);

                if (existing != null)
                {
                    context.Events.Remove(existing);
                }

                await context.Events.AddAsync(eventEntity, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new Exception($"Database error while saving event {eventEntity.ExternalId}: {ex.InnerException?.Message ?? ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Unexpected error while saving event {eventEntity.ExternalId}: {ex.Message}", ex);
            }
        }

        public async Task AddErrorAsync(ErrorEntity error, CancellationToken cancellationToken)
        {
            await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

            await context.Errors.AddAsync(error, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}