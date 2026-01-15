using Coink.UserManagement.Backend.Application.DTOs.Requests;
using FluentValidation;

namespace Coink.UserManagement.Backend.Api.Validators;

public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Phone)
            .NotEmpty()
            .Matches(@"^\d{7,15}$")
            .WithMessage("Phone number is not valid");

        RuleFor(x => x.Address)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.CountryId).GreaterThan(0);
        RuleFor(x => x.DepartmentId).GreaterThan(0);
        RuleFor(x => x.MunicipalityId).GreaterThan(0);
    }
}
