using FluentValidation;
using TCMS.Domain.Entities;
using TCMS.Shared.DTOs.Students;

namespace TCMS.Service.Validators.Students;

public class StudentCreateDtoValidator : AbstractValidator<StudentCreateDto>
{
    public StudentCreateDtoValidator()
    {
        RuleFor(X => X.FName)
            .NotEmpty().WithMessage("FName is required!")
            .Length(256).WithMessage("FName can not exceed 256 char!");

        RuleFor(X => X.LName)
            .NotEmpty().WithMessage("LName can not be empty!")
            .Length(256).WithMessage("LName can not exceed 256 char!");

        RuleFor(x => x.Age)
            .InclusiveBetween(18, 50);

        RuleFor(x => x.Gender)
            .IsEnumName(typeof(Gender), caseSensitive: false)
            .WithMessage("Invalid gender value.");

        RuleFor(X => X.Address)
            .NotEmpty().WithMessage("Address can not be empty!")
            .Length(256).WithMessage("Address can not exceed 256 char!");
    }
}
