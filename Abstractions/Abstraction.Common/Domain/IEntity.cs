namespace Abstractions.Abstraction.Common.Domain
{
    public class Entity
    {
        public Guid Id { get; protected set; }
        public string Name { get; protected set; } = string.Empty;
        public DateTime CreatedAt { get; protected set; }
    }
}