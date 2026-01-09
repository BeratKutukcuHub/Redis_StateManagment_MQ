namespace Abstractions.Abstraction.Logging.Provider
{
    public class LogContent<T>
    {
        public string Action { get; set; } = string.Empty;
        public T? Data { get; set; } 
        public Dictionary<string, string>? Errors { get; set; }
        
    }
}