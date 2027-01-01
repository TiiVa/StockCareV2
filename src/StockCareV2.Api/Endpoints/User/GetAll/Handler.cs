using FastEndpoints;
using StockCareV2.Application.Interfaces;

namespace StockCareV2.Api.Endpoints.User.GetAll
{
    public class Handler(IUnitOfWork uow) : Endpoint<EmptyRequest, Response>
    {
        public override void Configure()
        {
            Get("/users");
            AllowAnonymous();
        }

        public override async Task HandleAsync(EmptyRequest res, CancellationToken ct)
        {
            var users = await uow.UserRepository.GetAllAsync();

            Response = new Response
            {
                Users = users
            };

        }
    }
}
