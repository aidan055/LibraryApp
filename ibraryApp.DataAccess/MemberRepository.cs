using LibraryApp.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace LibraryApp.DataAccess
{
    public class MemberRepository : IBaseRepository<Member>
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["LibraryDbConn"].ConnectionString;

        public List<Member> GetAll()
        {
            var list = new List<Member>();
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT MemberId, FullName, Email FROM Members", conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Member
                    {
                        MemberId = Convert.ToInt32(reader["MemberId"]),
                        FullName = reader["FullName"].ToString(),
                        Email = reader["Email"] == DBNull.Value ? null : reader["Email"].ToString()
                    });
                }
            }
            return list;
        }

        public Member GetById(int id)
        {
            Member member = null;
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT MemberId, FullName, Email FROM Members WHERE MemberId = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    member = new Member
                    {
                        MemberId = Convert.ToInt32(reader["MemberId"]),
                        FullName = reader["FullName"].ToString(),
                        Email = reader["Email"] == DBNull.Value ? null : reader["Email"].ToString()
                    };
                }
            }
            return member;
        }

        public void Add(Member entity)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Members (FullName, Email) VALUES (@FullName, @Email)", conn);
                cmd.Parameters.AddWithValue("@FullName", entity.FullName);
                cmd.Parameters.AddWithValue("@Email", (object)entity.Email ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Member entity)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Members SET FullName = @FullName, Email = @Email WHERE MemberId = @MemberId", conn);
                cmd.Parameters.AddWithValue("@MemberId", entity.MemberId);
                cmd.Parameters.AddWithValue("@FullName", entity.FullName);
                cmd.Parameters.AddWithValue("@Email", (object)entity.Email ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Members WHERE MemberId = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}