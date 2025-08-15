using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Requests.ItSupport.Domain.Requests;
using Requests.ItSupport.Infrastructure.EventProcessing;
using Requests.Shared;
using Requests.Shared.Audit;
using Requests.Shared.Core;
using Requests.Shared.History;

namespace Requests.ItSupport.Infrastructure
{
    public class ItSupportDbContext : DbContext
    {
        private readonly ICurrentUserRepository _currentUserProvider;

        private readonly IDomainEventDispatcher _domainEventDispatcher;

        public DbSet<Request> Requests { get; set; }

        public DbSet<OutboxMessage> OutboxMessages { get; set; }

        public DbSet<EntityHistoryVersion> RequestHistorySnapshots { get; set; }

        public ItSupportDbContext(
            DbContextOptions<ItSupportDbContext> options,
            ICurrentUserRepository currentUserProvider,
            IDomainEventDispatcher domainEventDispatcher)
            : base(options)
        {
            _currentUserProvider = currentUserProvider;
            _domainEventDispatcher = domainEventDispatcher;

            ChangeTracker.StateChanged += UpdateTimestamps;
            ChangeTracker.Tracked += UpdateTimestamps;
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var aggregates = ChangeTracker
                .Entries<AggregateRoot>()
                .Select(s => s.Entity);
            var domainEvents = aggregates
                .SelectMany(s => s.DomainEvents)
                .ToList();

            foreach (var aggregate in aggregates)
            {
                aggregate.ClearDomainEvents();
            }

            foreach (var domainEvent in domainEvents)
            {
                await _domainEventDispatcher.DispatchAsync(domainEvent, cancellationToken);
            }

            foreach (var domainEvent in domainEvents)
            {
                var outboxMessage = new OutboxMessage(domainEvent);
                OutboxMessages.Add(outboxMessage);
            }

            return await base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateTimestamps(object? sender, EntityEntryEventArgs e)
        {
            var currentUserId = _currentUserProvider.GetId();

            var now = DateTime.Now;
            var entry = e.Entry;

            if (entry.State == EntityState.Added)
            {
                if (entry.Entity is IHasCreatedAt createdAt)
                {
                    createdAt.CreatedAt = now;
                }

                if (entry.Entity is IHasCreatedBy createdBy && createdBy.CreatedBy == default && currentUserId != default)
                {
                    createdBy.CreatedBy = currentUserId;
                }
            }

            if (entry.State is EntityState.Added or EntityState.Modified && entry.Entity is IHasUpdateAudit updateAudit && currentUserId != default)
            {
                updateAudit.UpdatedAt = now;
                updateAudit.UpdatedBy = currentUserId;
            }
        }
    }
}
