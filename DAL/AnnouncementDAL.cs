using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace LMS.DAL
{
    public class AnnouncementDAL
    {
        private readonly string connStr = "Server=.\\SQLEXPRESS;Database=LmsDb;Trusted_Connection=True;TrustServerCertificate=True;";
        // ---------------------------------------------------------------- CREATE (INSERT)
        public bool AddAnnouncement(string text)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "INSERT INTO Announcements (Body) VALUES (@Body)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Body", text);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        // ---------------------------------------------------------------- GET ALL (SELECT)
        public List<string> LoadAnnouncements()
        {
            List<string> list = new List<string>();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT Body FROM Announcements ORDER BY Id";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(reader["Body"].ToString());
                }
                reader.Close();
            }
            return list;
        }
    }
}