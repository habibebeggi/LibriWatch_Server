using FluentValidation;
using Server.Core.DTOs;

namespace Server.API.Validators
{
    public class BookDtoValidator: AbstractValidator<BookDto>
    {
        public BookDtoValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Kitap adı boş olamaz!")
                .MaximumLength(200).WithMessage("Kitap adı en fazla 200 karakter olabilir.");

            RuleFor(x => x.Author)
                .NotEmpty().WithMessage("Yazar ad boş olamaz.")
                .MaximumLength(50).WithMessage("Yazar adı en fazla 50 karakter olabilir.");

            RuleFor(x => x.PageCount)
                .GreaterThan(0).WithMessage("Sayfa sayısı 0' dan büyük olmalıdır.");

        }
    }
}
