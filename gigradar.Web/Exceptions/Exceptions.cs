namespace gigradar.Exceptions;

public static class AppExceptions
{
    public class BadRequestException : Exception
    {
        public IEnumerable<string> Errors { get; }

        public BadRequestException(string message, IEnumerable<string> errors)
            : base(message)
        {
            Errors = errors;
        }

        public BadRequestException(string message)
            : base(message)
        {
            Errors = Array.Empty<string>();
        }
    }

    public class NotFoundException : Exception
    {
        public NotFoundException(string message)
            : base(message)
        {
        }
    }

    public class UnauthorizedException : Exception
    {
        public UnauthorizedException(string message)
            : base(message)
        {
        }
    }

    public class ForbiddenException : Exception
    {
        public ForbiddenException(string message)
            : base(message)
        {
        }
    }

    public class ConflictException : Exception
    {
        public ConflictException(string message)
            : base(message)
        {
        }
    }
}