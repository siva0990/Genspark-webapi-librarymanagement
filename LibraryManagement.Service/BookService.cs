using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LibraryManagement.Models;
using LibraryManagement.Repository;

namespace LibraryManagement.Service
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<Book> AddBookAsync(Book book)
        {
            ValidateBook(book);
            return await _bookRepository.AddBookAsync(book);
        }

        public async Task<IEnumerable<Book>> GetAllBooksAsync()
        {
            return await _bookRepository.GetAllBooksAsync();
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await _bookRepository.GetBookByIdAsync(id);
        }

        public async Task<IEnumerable<Book>> SearchBooksByTitleAsync(string title)
        {
            return await _bookRepository.SearchBooksByTitleAsync(title);
        }

        private void ValidateBook(Book book)
        {
            if (!IsValidBook(book))
            {
                throw new BookValidationException(GetBookValidationError(book));
            }
        }

        private bool IsValidBook(Book book)
        {
            return !string.IsNullOrWhiteSpace(book.Title) &&
                   !string.IsNullOrWhiteSpace(book.Author) &&
                   book.AvailableCopies >= 0;
        }

        private string GetBookValidationError(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title))
                return "Book title should not be empty.";
            
            if (string.IsNullOrWhiteSpace(book.Author))
                return "Author name should not be empty.";
            
            if (book.AvailableCopies < 0)
                return "Available copies should be greater than or equal to 0.";

            return "Book validation failed.";
        }
    }
}
