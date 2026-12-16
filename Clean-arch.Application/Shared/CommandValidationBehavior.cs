
using FluentValidation;
using MediatR;
using Clean_arch.Application.Shared.Exceptions;

namespace Clean_arch.Application.Shared
{
    public class CommandValidationBehavior<TRequest, TResponse>
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public CommandValidationBehavior(
            IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            if (_validators.Any())
            {
                var context = new ValidationContext<TRequest>(request);

                var results = await Task.WhenAll(
                    _validators.Select(v =>
                        v.ValidateAsync(context, cancellationToken))
                );

                var failures = results
                    .SelectMany(r => r.Errors)
                    .Where(e => e != null)
                    .ToList();

                if (failures.Any())
                {
                    throw new InvalidCommandException(failures);
                }
            }

            return await next();
        }
    }
}
