using FluentValidation;
using Qec.Application.Address.Command.Update;

namespace Qec.Application.Address.Validator;

public class UpdateAddressCommandValidator : AbstractValidator<UpdateAddressCommand>
{
    public UpdateAddressCommandValidator()
    {
        RuleFor(x => x.Dto)
        .SetValidator(new UpdateAddressValidator());

    }
}