using LibraryApp.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace LibraryApp.DataAccess
{
    public class BookRepository : IBaseRepository<Book>
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["LibraryDbConn"].ConnectionString;

        public List<Book> GetAll()
        {
            var list = new List<Book>();
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT BookId, Title, PublishYear, AuthorId, Price FROM Books", conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Book
                    {
                        BookId = Convert.ToInt32(reader["BookId"]),
                        Title = reader["Title"].ToString(),
                        PublishYear = reader["PublishYear"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["PublishYear"]),
                        AuthorId = Convert.ToInt32(reader["AuthorId"]),
                        Price = Convert.ToDecimal(reader["Price"])
                    });
                }
            }
            return list;
        }

        public Book GetById(int id)
        {
            Book book = null;
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT BookId, Title, PublishYear, AuthorId, Price FROM Books WHERE BookId = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    book = new Book
                    {
                        BookId = Convert.ToInt32(reader["BookId"]),
                        Title = reader["Title"].ToString(),
                        PublishYear = reader["PublishYear"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["PublishYear"]),
                        AuthorId = Convert.ToInt32(reader["AuthorId"]),
                        Price = Convert.ToDecimal(reader["Price"])
                    };
                }
            }
            return book;
        }

        public void Add(Book entity)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Books (Title, PublishYear, AuthorId, Price) VALUES (@Title, @PublishYear, @AuthorId, @Price)", conn);
                cmd.Parameters.AddWithValue("@Title", entity.Title);
                cmd.Parameters.AddWithValue("@PublishYear", (object)entity.PublishYear ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AuthorId", entity.AuthorId);
                cmd.Parameters.AddWithValue("@Price", entity.Price);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Book entity)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Books SET Title = @Title, PublishYear = @PublishYear, AuthorId = @AuthorId, Price = @Price WHERE BookId = @BookId", conn);
                cmd.Parameters.AddWithValue("@BookId", entity.BookId);
                cmd.Parameters.AddWithValue("@Title", entity.Title);
                cmd.Parameters.AddWithValue("@PublishYear", (object)entity.PublishYear ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AuthorId", entity.AuthorId);
                cmd.Parameters.AddWithValue("@Price", entity.Price);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Books WHERE BookId = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}