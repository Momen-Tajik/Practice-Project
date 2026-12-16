
using FluentValidation.Results;

namespace Clean_arch.Application.Shared.Exceptions
{
    public class InvalidCommandException : BaseCommandException
    {
        public IEnumerable<ValidationFailure> Errors { get; }

        public InvalidCommandException()
        {
        }

        public InvalidCommandException(string message)
            : base(message)
        {
        }

        public InvalidCommandException(
            IEnumerable<ValidationFailure> errors)
            : base("Command validation failed.")
        {
            Errors = errors;
        }
    }
}
