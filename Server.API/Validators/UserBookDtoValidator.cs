using FluentValidation;
using Server.Core.DTOs;

namespace Server.API.Validators
{
    public class UserBookDtoValidator: AbstractValidator<UserBookDto>
    {
        public UserBookDtoValidator()
        {
            RuleFor(x=>x.UserId).
        }
    }
}
