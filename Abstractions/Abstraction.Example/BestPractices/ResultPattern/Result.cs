namespace Abstractions.Abstraction.Example.BestPractices.ResultPattern
{
    /// <summary>
    /// Result Pattern - Exception'sız hata yönetimi
    /// 
    /// Neden kullanırız?
    /// - Exception fırlatmak pahalıdır (performance)
    /// - Business logic hataları için exception uygun değil
    /// - Daha açık ve okunabilir kod
    /// - Functional programming yaklaşımı
    /// 
    /// Ne zaman kullanılır?
    /// - Validation hataları
    /// - Business rule ihlalleri
    /// - Beklenen hatalar (kullanıcı bulunamadı gibi)
    /// 
    /// Ne zaman kullanılmaz?
    /// - Beklenmeyen hatalar (database connection failed)
    /// - System level hatalar
    /// </summary>
    public class Result
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public string Error { get; }
        
        protected Result(bool isSuccess, string error)
        {
            if (isSuccess && !string.IsNullOrEmpty(error))
                throw new InvalidOperationException("Success result cannot have error");
            
            if (!isSuccess && string.IsNullOrEmpty(error))
                throw new InvalidOperationException("Failure result must have error");
            
            IsSuccess = isSuccess;
            Error = error;
        }
        
        public static Result Success() => new(true, string.Empty);
        public static Result Failure(string error) => new(false, error);
        
        public static Result<T> Success<T>(T value) => new(value, true, string.Empty);
        public static Result<T> Failure<T>(string error) => new(default!, false, error);
    }
    
    /// <summary>
    /// Generic Result Pattern - Değer döndüren işlemler için
    /// </summary>
    public class Result<T> : Result
    {
        public T Value { get; }
        
        internal Result(T value, bool isSuccess, string error) : base(isSuccess, error)
        {
            Value = value;
        }
        
        // Implicit conversion - Kullanımı kolaylaştırır
        public static implicit operator Result<T>(T value) => Success(value);
    }
    
    // Kullanım Örneği
    public class UserService
    {
        public Result<User> GetUserById(Guid id)
        {
            // Kullanıcı bulunamadı - Exception değil, Result döndür
            if (id == Guid.Empty)
                return Result.Failure<User>("User ID cannot be empty");
            
            var user = new User { Id = id, Name = "John Doe" };
            
            if (user == null)
                return Result.Failure<User>("User not found");
            
            return Result.Success(user);
        }
        
        public async Task<Result> UpdateUserEmailAsync(Guid userId, string newEmail)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(newEmail))
                return Result.Failure("Email cannot be empty");
            
            // Business logic
            var userResult = GetUserById(userId);
            if (userResult.IsFailure)
                return Result.Failure(userResult.Error);
            
            // Update işlemi...
            
            return Result.Success();
        }
    }
    
    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
