using StockCareV2.Application.DTOs;

namespace StockCareV2.Api.Endpoints.User.GetAll
{
    public class Response
    {
        public IEnumerable<UserDto> Users { get; set; }
    }
}
