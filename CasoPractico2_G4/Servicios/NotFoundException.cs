using System;

namespace Servicios
{
    // 404
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }

    // 409 
    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message) { }
    }

    // 422 
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message) : base(message) { }
    }
}
