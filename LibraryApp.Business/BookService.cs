using LibraryApp.DataAccess;
using LibraryApp.Entities;
using System;
using System.Collections.Generic;

namespace LibraryApp.Business
{
    public class BookService
    {
        private readonly IBaseRepository<Book> _bookRepo = new BookRepository();

        public List<Book> GetAllBooks() => _bookRepo.GetAll();
        public Book GetBookById(int id) => _bookRepo.GetById(id);

        public void AddBook(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title))
                throw new Exception("Kitabın adı daxil edilməlidir.");
            _bookRepo.Add(book);
        }

        public void UpdateBook(Book book) => _bookRepo.Update(book);
        public void DeleteBook(int id) => _bookRepo.Delete(id);
    }
}