using FluentValidation;
using Lib.Server.Dtos;

namespace Lib.Server.Validations.Book
{
    public class UpdateBookValidator : AbstractValidator<BookDtoRequest>
    {
        public UpdateBookValidator()
        {
            RuleFor(x => x.Title)
               .NotEmpty()
               .WithMessage("El titulo no puede estar nulo.");

            RuleFor(x => x.Title)
                .MaximumLength(50)
                .WithMessage("El titulo no puede superar los 50 caracteres.");

            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage("La descripción no puede estar nulo.");

            RuleFor(x => x.Description)
                .MaximumLength(100)
                .WithMessage("La descripción no puede superar los 100 caracteres.");

            RuleFor(x => x.Year)
                .NotEmpty()
                .WithMessage("El año de publicación no puede estar nulo.");

            RuleFor(x => x.Year)
                .LessThan(10000)
                .WithMessage("El año de publicación no puede superar los 4 caracteres.");

            RuleFor(x => x.Year)
                .NotEqual(0)
                .WithMessage("El año de publicación no puede superar los 4 caracteres.");

            RuleFor(x => x.Year)
               .NotEmpty()
               .WithMessage("El año de publicación no puede estar nulo.");

            RuleFor(x => x.Year)
                .LessThan(10000)
                .WithMessage("El año de publicación no puede superar los 4 caracteres.");

            RuleFor(x => x.Genre)
                .IsInEnum()
                .WithMessage("El genero ingresado no es valido.");
        }
    }
}
