using FluentValidation;
using Server.Core.DTOs;

namespace Server.API.Validators
{
    public class MovieDtoValidator: AbstractValidator<MovieDto>
    {
        public MovieDtoValidator()
        {
            Include(new MediaDtoValidator());

            RuleFor(x => x.Duration)
                .InclusiveBetween(0, 600).WithMessage("Süre 0 ile 600 dakika arasında olmalıdır.");

        }
    }
}
