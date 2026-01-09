
namespace Abstractions.Abstraction.Common.Domain
{
    public class AdvancedEntity : Entity, IAggregateRoot
    {
        private readonly List<IDomainEvent> _events = new List<IDomainEvent>();
        public IReadOnlyList<IDomainEvent> Events { get => _events; }
    }
}