using LibraryApp.DataAccess;
using LibraryApp.Entities;
using System;
using System.Collections.Generic;

namespace LibraryApp.Business
{
    public class AuthorService
    {
        private readonly IBaseRepository<Author> _authorRepo = new AuthorRepository();

        public List<Author> GetAllAuthors() => _authorRepo.GetAll();
        public Author GetAuthorById(int id) => _authorRepo.GetById(id);

        public void AddAuthor(Author author)
        {
            if (string.IsNullOrWhiteSpace(author.FullName))
                throw new Exception("Müəllifin adı boş ola bilməz.");
            _authorRepo.Add(author);
        }

        public void UpdateAuthor(Author author) => _authorRepo.Update(author);
        public void DeleteAuthor(int id) => _authorRepo.Delete(id);
    }
}