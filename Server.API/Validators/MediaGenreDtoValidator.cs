using FluentValidation;
using Server.Core.DTOs;

namespace Server.API.Validators
{
    public class MediaGenreDtoValidator: AbstractValidator<MediaGenreDto>
    {
        public MediaGenreDtoValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Geçersiz tür ID' si");
          
        }
    }
}
