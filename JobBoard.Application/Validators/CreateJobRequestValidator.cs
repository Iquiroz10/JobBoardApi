using FluentValidation;
using JobBoard.Application.DTOs.Jobs;
namespace JobBoard.Application.Validators;

public class CreateJobRequestValidator : AbstractValidator<CreateJobRequest>
{
    public CreateJobRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(100);

        // continúa con los demás campos
        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.Company)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Location)
            .NotEmpty()
            .MaximumLength(100);

       RuleFor(x => x.Salary)
            .GreaterThan(0)
            .When(x => x.Salary.HasValue);
    }

}