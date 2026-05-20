using System;

namespace LibraryManagement.Models
{
    public class MemberValidationException : Exception
    {
        public MemberValidationException(string message) : base(message)
        {
        }

        public MemberValidationException(string message, Exception innerException) 
            : base(message, innerException)
        {
        }
    }
}
