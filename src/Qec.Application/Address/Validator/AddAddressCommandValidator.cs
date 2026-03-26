using FluentValidation;
using Qec.Application.Address.Command.AddAddress;

namespace Qec.Application.Address.Validator;

public class AddAddressCommandValidator : AbstractValidator<AddAddressCommand>
{
    public AddAddressCommandValidator()
    {
        RuleFor(x => x.Dto)
        .SetValidator(new AddressDtoValidator());
    }
}