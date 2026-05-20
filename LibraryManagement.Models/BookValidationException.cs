using System;

namespace LibraryManagement.Models
{
    public class BookValidationException : Exception
    {
        public BookValidationException(string message) : base(message)
        {
        }

        public BookValidationException(string message, Exception innerException) 
            : base(message, innerException)
        {
        }
    }
}
