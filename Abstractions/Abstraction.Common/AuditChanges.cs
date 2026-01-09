namespace Abstractions.Abstraction.Common
{
    public class AuditChanges
    {
        public string? PropertyName { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
    }
}