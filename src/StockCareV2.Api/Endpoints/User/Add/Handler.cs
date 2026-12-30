using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using StockCareV2.Application.DTOs;
using StockCareV2.Application.Interfaces;

namespace StockCareV2.Api.Endpoints.User.Add
{
    public class Handler(IUnitOfWork uow) : Endpoint<Request, Results<Ok, BadRequest>>
    {
        public override void Configure()
        {
            Post("/users");
            AllowAnonymous();
        }

        public override async Task<Results<Ok, BadRequest>> HandleAsync(Request req, CancellationToken ct)
        {
            var users = await uow.UserRepository.GetAllAsync();

            var newUser = new UserDto()
            {
                FirstName = req.FirstName,
                LastName = req.LastName,
                UserName = req.UserName,
                Email = req.Email,
                IsActive = true
            };

            if(users.Any(u => u.UserName == newUser.UserName))
            {
                return TypedResults.BadRequest();
            }

            await uow.UserRepository.AddAsync(newUser);

            await uow.CommitAsync();

            return TypedResults.Ok();
        }
    }
}
