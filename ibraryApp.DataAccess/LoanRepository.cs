using LibraryApp.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace LibraryApp.DataAccess
{
    public class LoanRepository : IBaseRepository<Loan>
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["LibraryDbConn"].ConnectionString;

        public List<Loan> GetAll()
        {
            var list = new List<Loan>();
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT LoanId, BookId, MemberId, LoanDate, ReturnDate FROM Loans", conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Loan
                    {
                        LoanId = Convert.ToInt32(reader["LoanId"]),
                        BookId = Convert.ToInt32(reader["BookId"]),
                        MemberId = Convert.ToInt32(reader["MemberId"]),
                        LoanDate = Convert.ToDateTime(reader["LoanDate"]),
                        ReturnDate = reader["ReturnDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["ReturnDate"])
                    });
                }
            }
            return list;
        }

        public Loan GetById(int id)
        {
            Loan loan = null;
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT LoanId, BookId, MemberId, LoanDate, ReturnDate FROM Loans WHERE LoanId = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    loan = new Loan
                    {
                        LoanId = Convert.ToInt32(reader["LoanId"]),
                        BookId = Convert.ToInt32(reader["BookId"]),
                        MemberId = Convert.ToInt32(reader["MemberId"]),
                        LoanDate = Convert.ToDateTime(reader["LoanDate"]),
                        ReturnDate = reader["ReturnDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["ReturnDate"])
                    };
                }
            }
            return loan;
        }

        public void Add(Loan entity)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Loans (BookId, MemberId, LoanDate, ReturnDate) VALUES (@BookId, @MemberId, @LoanDate, @ReturnDate)", conn);
                cmd.Parameters.AddWithValue("@BookId", entity.BookId);
                cmd.Parameters.AddWithValue("@MemberId", entity.MemberId);
                cmd.Parameters.AddWithValue("@LoanDate", entity.LoanDate);
                cmd.Parameters.AddWithValue("@ReturnDate", (object)entity.ReturnDate ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Loan entity)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Loans SET BookId = @BookId, MemberId = @MemberId, LoanDate = @LoanDate, ReturnDate = @ReturnDate WHERE LoanId = @LoanId", conn);
                cmd.Parameters.AddWithValue("@LoanId", entity.LoanId);
                cmd.Parameters.AddWithValue("@BookId", entity.BookId);
                cmd.Parameters.AddWithValue("@MemberId", entity.MemberId);
                cmd.Parameters.AddWithValue("@LoanDate", entity.LoanDate);
                cmd.Parameters.AddWithValue("@ReturnDate", (object)entity.ReturnDate ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Loans WHERE LoanId = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}