using FluentValidation;
using LearnAPIBasics.Models;

namespace LearnAPIBasics.Validators;

/// <summary>
/// FluentValidation validator for CreateBookDto.
/// Validates input data when creating a new book.
/// </summary>
public class CreateBookDtoValidator : AbstractValidator<CreateBookDto>
{
    public CreateBookDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters");

        RuleFor(x => x.Author)
            .NotEmpty().WithMessage("Author is required")
            .MaximumLength(100).WithMessage("Author must not exceed 100 characters");

        RuleFor(x => x.ISBN)
            .MaximumLength(20).WithMessage("ISBN must not exceed 20 characters")
            .Matches(@"^[0-9\-]+$").When(x => !string.IsNullOrEmpty(x.ISBN))
            .WithMessage("ISBN must contain only numbers and hyphens");

        RuleFor(x => x.PublishedDate)
            .NotEmpty().WithMessage("Published date is required")
            .LessThanOrEqualTo(DateTime.Today).WithMessage("Published date cannot be in the future");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must be greater than 0")
            .LessThanOrEqualTo(10000).WithMessage("Price must not exceed 10,000");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters");
    }
}

