using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;

namespace Restaurants.Application.Users.Commands.UpdateUserDetails
{
    internal class UpdateUserDetailsCommandHandler(ILogger<UpdateUserDetailsCommandHandler> logger,
        IUserContext userContext,IUserStore<User> userStore) : IRequestHandler<UpdateUserDetailsCommand>
    {
        public async Task Handle(UpdateUserDetailsCommand request, CancellationToken cancellationToken)
        {
            var user = userContext.GetCurrentUser();
            logger.LogInformation("Updating User : {UserId}, with {@Request}", user!.Id, request);
            var DbUser = await userStore.FindByIdAsync(user.Id, cancellationToken);
            if (DbUser == null)
                throw new NotFoundException(nameof(user), user!.Id);
            DbUser.Nationality = request.Nationality;
            DbUser.DateOfBirth = request.DateOfBirth;

            await userStore.UpdateAsync(DbUser, cancellationToken);
        }
    }
}
