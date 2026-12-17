using LibraryApp.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace LibraryApp.DataAccess
{
    public class AuthorRepository : IBaseRepository<Author>
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["LibraryDbConn"].ConnectionString;

        public List<Author> GetAll()
        {
            var list = new List<Author>();
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT AuthorId, FullName FROM Authors", conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Author
                    {
                        AuthorId = Convert.ToInt32(reader["AuthorId"]),
                        FullName = reader["FullName"].ToString()
                    });
                }
            }
            return list;
        }

        public Author GetById(int id)
        {
            Author author = null;
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT AuthorId, FullName FROM Authors WHERE AuthorId = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    author = new Author
                    {
                        AuthorId = Convert.ToInt32(reader["AuthorId"]),
                        FullName = reader["FullName"].ToString()
                    };
                }
            }
            return author;
        }

        public void Add(Author entity)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Authors (FullName) VALUES (@FullName)", conn);
                cmd.Parameters.AddWithValue("@FullName", entity.FullName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Author entity)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Authors SET FullName = @FullName WHERE AuthorId = @AuthorId", conn);
                cmd.Parameters.AddWithValue("@AuthorId", entity.AuthorId);
                cmd.Parameters.AddWithValue("@FullName", entity.FullName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Authors WHERE AuthorId = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}