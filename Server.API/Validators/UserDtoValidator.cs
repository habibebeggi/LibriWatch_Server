using FluentValidation;
using Server.Core.DTOs;

namespace Server.API.Validators
{
    public class UserDtoValidator: AbstractValidator<UserDto>
    {
        public UserDtoValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Kullanıcı adı boş olamaz.")
                .MinimumLength(6).WithMessage("Kullanıcı adı en az 6 karakter olmalıdır.")
                .MaximumLength(20).WithMessage("Kullanıcı adı en fazla 20 karakter olmalıdır.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email boş olmaz")
                .EmailAddress().WithMessage("Geçerli bir email adresi giriniz");
        }
    }
}
