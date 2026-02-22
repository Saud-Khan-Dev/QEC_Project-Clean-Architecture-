using FluentValidation;
using MediatR;

namespace Qec.Application.Users.Common.Behavior;

public class ValidatorBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators) : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
  public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
  {
    if (!validators.Any())
    {
      return await next();
    }

    var context = new ValidationContext<TRequest>(request);
    var failures = validators
      .Select(v => v.Validate(context))
      .SelectMany(e => e.Errors)
      .Where(f => f != null)
      .ToList();

    if (failures.Any())
    {
      throw new ValidationException(failures);
    }
    return await next(cancellationToken);
  }
}