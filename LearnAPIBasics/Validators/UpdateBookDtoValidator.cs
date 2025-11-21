using FluentValidation;
using LearnAPIBasics.Models;

namespace LearnAPIBasics.Validators;

/// <summary>
/// FluentValidation validator for UpdateBookDto.
/// Validates input data when updating a book (supports partial updates).
/// </summary>
public class UpdateBookDtoValidator : AbstractValidator<UpdateBookDto>
{
    public UpdateBookDtoValidator()
    {
        // For partial updates, all fields are optional, but if provided, they must be valid
        RuleFor(x => x.Title)
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters")
            .NotEmpty().When(x => x.Title != null).WithMessage("Title cannot be empty if provided");

        RuleFor(x => x.Author)
            .MaximumLength(100).WithMessage("Author must not exceed 100 characters")
            .NotEmpty().When(x => x.Author != null).WithMessage("Author cannot be empty if provided");

        RuleFor(x => x.ISBN)
            .MaximumLength(20).WithMessage("ISBN must not exceed 20 characters")
            .Matches(@"^[0-9\-]+$").When(x => !string.IsNullOrEmpty(x.ISBN))
            .WithMessage("ISBN must contain only numbers and hyphens");

        RuleFor(x => x.PublishedDate)
            .LessThanOrEqualTo(DateTime.Today).When(x => x.PublishedDate.HasValue)
            .WithMessage("Published date cannot be in the future");

        RuleFor(x => x.Price)
            .GreaterThan(0).When(x => x.Price.HasValue).WithMessage("Price must be greater than 0")
            .LessThanOrEqualTo(10000).When(x => x.Price.HasValue).WithMessage("Price must not exceed 10,000");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters");
    }
}

