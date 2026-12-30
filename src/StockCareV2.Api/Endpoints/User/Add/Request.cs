using StockCareV2.Application.DTOs;

namespace StockCareV2.Api.Endpoints.User.Add
{
    public class Request
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string UserName { get; set; } = null!;
        public string? Email { get; set; }
        public bool IsActive { get; set; }
        public List<OrderDto>? Orders { get; set; }
    }
}
