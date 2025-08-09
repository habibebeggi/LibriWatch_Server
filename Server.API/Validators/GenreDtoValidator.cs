using FluentValidation;
using Server.Core.Entities;

namespace Server.API.Validators
{
    public class GenreDtoValidator:AbstractValidator<Genre>
    {
        public GenreDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Tür adı boş geçilemez.")
                .MaximumLength(15).WithMessage("Tür adı en fazla 15 karakter olabilir.");
        }
    }
}
