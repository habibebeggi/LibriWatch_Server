using FluentValidation;
using Server.Core.DTOs;

namespace Server.API.Validators
{
    public class SeriesDtoValidator:AbstractValidator<SeriesDto>
    {
        public SeriesDtoValidator()
        {
            Include(new MediaDtoValidator());

            RuleFor(x => x.Seasons).GreaterThan(0).WithMessage("Sezon sayısı en az 1 olmalıdır.")
                .LessThanOrEqualTo(100).WithMessage("Sezon sayısı 100' den fazla olamaz");

            RuleFor(x => x.Episodes).GreaterThan(0).WithMessage("Bölüm sayısı en az 1 olmalıdır.")
                .LessThanOrEqualTo(1000).WithMessage("Bölüm sayısı 1000' den fazla olamaz.");
        }
    }
}
