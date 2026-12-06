using System;
using System.Collections.Generic;
using System.Linq;
using LMS.DAL;
using LMS.ML;

namespace LMS.BL
{
    public class StudentBL
    {
        private List<Student> students;
        private StudentDAL dal = new StudentDAL();

        public StudentBL()
        {
            students = dal.LoadStudents();
        }
        public bool RegisterStudent(Student s, out string error)
        {
            error = Validate(s);
            if (error != "") return false;

            foreach (Student x in students)
            {
                if (x.Id == s.Id)
                {
                    error = "This ID already exists.";
                    return false;
                }
                if (x.Username.ToLower() == s.Username.ToLower())
                {
                    error = "This username already exists.";
                    return false;
                }
            }

            s.Name = s.Name.Trim();
            s.Username = s.Username.Trim();
            s.Gpa = CalculateGpaFromMarks(s.Marks1, s.Marks2, s.Marks3);

            if (!dal.AddStudent(s))
            {
                error = "Student could not be saved.";
                return false;
            }

            students.Add(s);
            return true;
        }

        private string Validate(Student s)
        {
            if (s.Id <= 0) return "ID must be greater than 0.";
            if (s.Name == "" || s.Name == null)
            {
                return "Name cannot be empty.";
            }

            if (s.Username == "" || s.Username == null)
            {
                return "Username cannot be empty.";
            }

            if (s.Password == null || s.Password == "" || s.Password.Length < 4)
            {
                return "Password must be at least 4 characters.";
            }
            if (!s.Email.Contains("@") || !s.Email.Contains(".")) return "Email is not valid.";
            if (!MarksOk(s.Marks1) || !MarksOk(s.Marks2) || !MarksOk(s.Marks3))
                return "Marks must be between 0 and 100.";
            if (s.Attendance < 0 || s.Attendance > 100) return "Attendance must be between 0 and 100.";
            return "";
        }

        private bool MarksOk(int m)
        {
            return m >= 0 && m <= 100;
        }

        public Student Login(string username, string password)
        {
            if (username == null || username.Trim() == "" || password == null || password.Trim() == "")
            {
                return null;
            }

            username = username.Trim();

            foreach (Student s in students)
            {
                if (s.Username != null && s.Username.ToLower() == username.ToLower()
                    && s.Password == password)
                {
                    return s;
                }
            }

            return null;
        }

        public List<Student> GetAllStudents()
        {
            return students;
        }

        public Student FindById(int id)
        {
            foreach (Student s in students)
            {
                if (s.Id == id) return s;
            }
            return null;
        }

        public bool UpdateMarks(int id, int m1, int m2, int m3, out string error)
        {
            error = "";
            Student s = FindById(id);
            if (s == null) { error = "Student not found."; return false; }
            if (!MarksOk(m1) || !MarksOk(m2) || !MarksOk(m3))
            {
                error = "Marks must be between 0 and 100.";
                return false;
            }

            s.Marks1 = m1;
            s.Marks2 = m2;
            s.Marks3 = m3;
            s.Gpa = CalculateGpaFromMarks(m1, m2, m3);

            if (!dal.UpdateStudent(s))
            {
                error = "Update failed.";
                return false;
            }
            return true;
        }

        public bool DeleteStudent(int id)
        {
            Student s = FindById(id);
            if (s == null) return false;

            if (!dal.DeleteStudent(id)) return false;

            students.Remove(s);
            return true;
        }

        public List<Student> SortByGpa()
        {
            return students.OrderByDescending(s => s.Gpa).ToList();
        }

        public List<Student> SearchList(string text)
        {
            text = text.Trim().ToLower();
            return students.Where(s => s.Name.ToLower().Contains(text)
                                    || s.Username.ToLower().Contains(text)).ToList();
        }

        public int GetTotalStudents()
        {
            return students.Count;
        }

        public float GetAverageGpa()
        {
            if (students.Count == 0) return 0;
            return students.Average(s => s.Gpa);
        }

        public bool UnregisterSubject(int studentId, int subjectNumber)
        {
            Student s = FindById(studentId);
            if (s == null) return false;

            if (subjectNumber == 1) s.Subject1 = "-";
            else if (subjectNumber == 2) s.Subject2 = "-";
            else if (subjectNumber == 3) s.Subject3 = "-";
            else return false;

            return dal.UpdateStudent(s);
        }

        public float CalculateGpaFromMarks(float m1, float m2, float m3)
        {
            float weighted = (m1 * 0.35f) + (m2 * 0.3f) + (m3 * 0.35f);

            if (weighted > 75) return 4.0f;
            else if (weighted > 60) return 3.5f;
            else if (weighted > 50) return 3.0f;
            else if (weighted > 40) return 2.5f;
            else if (weighted > 30) return 2.0f;
            else return 0.0f;
        }
    }
}