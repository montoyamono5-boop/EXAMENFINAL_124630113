namespace IncidenciasApi.Dominio.Exceptions
{
    public class DomainException : Exception
    {
        public DomainException(string message) : base(message) { }
    }

    public class NotFoundException : DomainException
    {
        public NotFoundException(string message) : base(message) { }
    }

    public class ValidationException : DomainException
    {
        public ValidationException(string message) : base(message) { }
    }

    public class UnauthorizedDomainException : DomainException
    {
        public UnauthorizedDomainException(string message) : base(message) { }
    }
}
