namespace Abstractions.Abstraction.Example.BestPractices.FluentValidation
{
    /// <summary>
    /// Fluent Validation Pattern
    /// 
    /// Neden kullanırız?
    /// - Validation mantığını domain'den ayırır
    /// - Okunabilir ve zincirleme syntax
    /// - Yeniden kullanılabilir validation kuralları
    /// - Test edilebilir
    /// 
    /// Not: Bu basit bir örnek. Production'da FluentValidation NuGet paketi kullanılır.
    /// </summary>
    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; } = new();
    }
    
    public class Order
    {
        public Guid Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public List<OrderItem> Items { get; set; } = new();
    }
    
    public class OrderItem
    {
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
    
    /// <summary>
    /// Order için validation kuralları
    /// </summary>
    public class OrderValidator
    {
        public ValidationResult Validate(Order order)
        {
            var result = new ValidationResult { IsValid = true };
            
            // Customer Name validation
            if (string.IsNullOrWhiteSpace(order.CustomerName))
            {
                result.IsValid = false;
                result.Errors.Add("Customer name is required");
            }
            else if (order.CustomerName.Length < 3)
            {
                result.IsValid = false;
                result.Errors.Add("Customer name must be at least 3 characters");
            }
            
            // Email validation
            if (string.IsNullOrWhiteSpace(order.Email))
            {
                result.IsValid = false;
                result.Errors.Add("Email is required");
            }
            else if (!order.Email.Contains("@"))
            {
                result.IsValid = false;
                result.Errors.Add("Invalid email format");
            }
            
            // Total Amount validation
            if (order.TotalAmount <= 0)
            {
                result.IsValid = false;
                result.Errors.Add("Total amount must be greater than zero");
            }
            
            // Items validation
            if (order.Items == null || order.Items.Count == 0)
            {
                result.IsValid = false;
                result.Errors.Add("Order must have at least one item");
            }
            else
            {
                foreach (var item in order.Items)
                {
                    if (item.Quantity <= 0)
                    {
                        result.IsValid = false;
                        result.Errors.Add($"Quantity for {item.ProductName} must be greater than zero");
                    }
                    
                    if (item.Price <= 0)
                    {
                        result.IsValid = false;
                        result.Errors.Add($"Price for {item.ProductName} must be greater than zero");
                    }
                }
            }
            
            return result;
        }
    }
    
    // Kullanım örneği
    public class OrderService
    {
        private readonly OrderValidator _validator;
        
        public OrderService()
        {
            _validator = new OrderValidator();
        }
        
        public ValidationResult CreateOrder(Order order)
        {
            // Önce validate et
            var validationResult = _validator.Validate(order);
            
            if (!validationResult.IsValid)
            {
                // Validation başarısız - hataları döndür
                return validationResult;
            }
            
            // Validation başarılı - işleme devam et
            // ... order creation logic
            
            return validationResult;
        }
    }
}
