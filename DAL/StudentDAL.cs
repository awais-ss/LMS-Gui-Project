using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using LMS.ML;

namespace LMS.DAL
{
    public class StudentDAL
    {
        private readonly string connStr = "Server=.\\SQLEXPRESS;Database=LmsDb;Trusted_Connection=True;TrustServerCertificate=True;";
        private const string Columns = @"Id, Name, Username, Password, Email, Subject1, Subject2, Subject3,
                                         Marks1, Marks2, Marks3, Attendance, Gpa";

        // ---------------------------------------------------------------- CREATE (INSERT)
        public bool AddStudent(Student s)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = $@"INSERT INTO Students ({Columns})
                                  VALUES (@Id, @Name, @Username, @Password, @Email,
                                          @Subject1, @Subject2, @Subject3,
                                          @Marks1, @Marks2, @Marks3, @Attendance, @Gpa)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", s.Id);
                cmd.Parameters.AddWithValue("@Name", s.Name);
                cmd.Parameters.AddWithValue("@Username", s.Username);
                cmd.Parameters.AddWithValue("@Password", s.Password);
                cmd.Parameters.AddWithValue("@Email", s.Email);
                cmd.Parameters.AddWithValue("@Subject1", s.Subject1);
                cmd.Parameters.AddWithValue("@Subject2", s.Subject2);
                cmd.Parameters.AddWithValue("@Subject3", s.Subject3);
                cmd.Parameters.AddWithValue("@Marks1", s.Marks1);
                cmd.Parameters.AddWithValue("@Marks2", s.Marks2);
                cmd.Parameters.AddWithValue("@Marks3", s.Marks3);
                cmd.Parameters.AddWithValue("@Attendance", s.Attendance);
                cmd.Parameters.AddWithValue("@Gpa", s.Gpa);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        // ---------------------------------------------------------------- UPDATE
        // marks, subjects and attendance all get updated from here
        public bool UpdateStudent(Student s)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"UPDATE Students
                                 SET Name=@Name, Username=@Username, Password=@Password, Email=@Email,
                                     Subject1=@Subject1, Subject2=@Subject2, Subject3=@Subject3,
                                     Marks1=@Marks1, Marks2=@Marks2, Marks3=@Marks3,
                                     Attendance=@Attendance, Gpa=@Gpa
                                 WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", s.Id);
                cmd.Parameters.AddWithValue("@Name", s.Name);
                cmd.Parameters.AddWithValue("@Username", s.Username);
                cmd.Parameters.AddWithValue("@Password", s.Password);
                cmd.Parameters.AddWithValue("@Email", s.Email);
                cmd.Parameters.AddWithValue("@Subject1", s.Subject1);
                cmd.Parameters.AddWithValue("@Subject2", s.Subject2);
                cmd.Parameters.AddWithValue("@Subject3", s.Subject3);
                cmd.Parameters.AddWithValue("@Marks1", s.Marks1);
                cmd.Parameters.AddWithValue("@Marks2", s.Marks2);
                cmd.Parameters.AddWithValue("@Marks3", s.Marks3);
                cmd.Parameters.AddWithValue("@Attendance", s.Attendance);
                cmd.Parameters.AddWithValue("@Gpa", s.Gpa);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;          // false = is Id ka student mila hi nahi
            }
        }

        // ---------------------------------------------------------------- DELETE
        public bool DeleteStudent(int id)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "DELETE FROM Students WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        // ---------------------------------------------------------------- GET ALL (SELECT)
        public List<Student> LoadStudents()
        {
            List<Student> list = new List<Student>();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = $"SELECT {Columns} FROM Students";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())                       // har row ke liye
                {
                    list.Add(ReadStudent(reader));          // row -> object -> list
                }
                reader.Close();
            }
            return list;
        }

        // ---------------------------------------------------------------- FIND BY ID (SELECT, one row)
        public Student GetStudentById(int id)
        {
            Student student = null;                          // na mile to null
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = $"SELECT {Columns} FROM Students WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())                           // ek hi row chahiye: if
                {
                    student = ReadStudent(reader);
                }
                reader.Close();
            }
            return student;
        }

        // ek row ko Student object me badalna (LoadStudents aur GetStudentById dono use karte hain)
        private Student ReadStudent(SqlDataReader reader)
        {
            Student s = new Student();
            s.Id = Convert.ToInt32(reader["Id"]);
            s.Name = reader["Name"].ToString();
            s.Username = reader["Username"].ToString();
            s.Password = reader["Password"].ToString();
            s.Email = reader["Email"].ToString();
            s.Subject1 = reader["Subject1"].ToString();
            s.Subject2 = reader["Subject2"].ToString();
            s.Subject3 = reader["Subject3"].ToString();
            s.Marks1 = Convert.ToInt32(reader["Marks1"]);
            s.Marks2 = Convert.ToInt32(reader["Marks2"]);
            s.Marks3 = Convert.ToInt32(reader["Marks3"]);
            s.Attendance = Convert.ToSingle(reader["Attendance"]);
            s.Gpa = Convert.ToSingle(reader["Gpa"]);
            return s;
        }
    }
}