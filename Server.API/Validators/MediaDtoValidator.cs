using FluentValidation;
using Server.Core.DTOs;
using Server.Core.Entities;

namespace Server.API.Validators
{
    public class MediaDtoValidator:AbstractValidator<MediaDto>
    {
        public MediaDtoValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Medya adı boş geçilemez")
                .MaximumLength(200).WithMessage("Medya adı en fazla 200 karakter olabilir");

            RuleFor(x => x.Description)
                .MaximumLength(250).WithMessage("Açıklama en fazla 250 karakter olabilir.");

            RuleFor(x => x.Rating).InclusiveBetween(0, 10).WithMessage("Puan 0 ile 10 arasında olmalıdır.");
            RuleFor(x => x.PublishDate).LessThanOrEqualTo(DateTime.Now).WithMessage("Yayın tarihi bugünden sonra olamaz.");

            RuleFor(x => x.MediaType).IsInEnum().WithMessage("Geçersiz medya tipi(Medya tipi dizi/film olmalıdır.)!");

            RuleFor(x => x.MediaGenres).NotNull().WithMessage("İçerik türü(aksiyon, komedi vs.) boş olamaz. ")
                .Must(genres => genres.Count > 0).WithMessage("En az bir tür seçilmelidir.");

        }
    }
}
