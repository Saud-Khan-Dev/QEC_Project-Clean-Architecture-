using FluentValidation;
using Qec.Application.Address.DTO;

namespace Qec.Application.Address.Validator;

public class AddressDtoValidator : AbstractValidator<AddressDto>
{
    public AddressDtoValidator()
    {
        RuleFor(x => x.OrganizationId)
           .GreaterThan(0)
           .WithMessage("OrganizationId must be greater than 0");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("City is required")
            .MaximumLength(100).WithMessage("City must not exceed 100 characters")
            .Matches("^[a-zA-Z ]+$").WithMessage("City can only contain letters and spaces");

        RuleFor(x => x.Country)
            .NotEmpty().WithMessage("Country is required")
            .MaximumLength(100).WithMessage("Country must not exceed 100 characters")
            .Matches("^[a-zA-Z ]+$").WithMessage("Country can only contain letters and spaces");

        RuleFor(x => x.StreetNo)
            .NotEmpty().WithMessage("StreetNo is required")
            .MaximumLength(50).WithMessage("StreetNo must not exceed 50 characters");
    }
}