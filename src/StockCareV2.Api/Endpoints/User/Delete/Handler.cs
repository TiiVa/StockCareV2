using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using StockCareV2.Application.Interfaces;

namespace StockCareV2.Api.Endpoints.User.Delete
{
    public class Handler(IUnitOfWork uow) : Endpoint<Request, Results<Ok, NotFound>>
    {
        public override void Configure()
        {
            Delete("users/{id}");
            AllowAnonymous();
        }

        public override async Task<Results<Ok, NotFound>> HandleAsync(Request req, CancellationToken ct)
        {
            var userToDelete = await uow.UserRepository.GetByIdAsync(req.Id);

            if(req.Id == Guid.Empty)
            {
                return TypedResults.NotFound();
            }

            return TypedResults.Ok();
        }
    }
}
