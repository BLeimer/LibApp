using FluentValidation;
using Lib.Server.Dtos;

namespace Lib.Server.Validations.Author
{
    public class CreateAuthorValidator : AbstractValidator<AuthorDtoRequest>
    {
        public CreateAuthorValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("El nombre no puede estar nulo.");

            RuleFor(x => x.Name)
                .MaximumLength(200)
                .WithMessage("El nombre no puede superar los 200 caracteres.");

            RuleFor(x => x.Nationality)
                .NotEmpty()
                .WithMessage("La nacionalidad no puede estar nulo.");

            RuleFor(x => x.Name)
                .MaximumLength(200)
                .WithMessage("La nacionalidad no puede superar los 200 caracteres.");
        }
    }
}
