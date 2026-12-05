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
                    error = "Id Already exists";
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

            students.Add(s);
            dal.SaveStudents(students);
            return true;
        }

        private string Validate(Student s)
        {
            if (s.Id <= 0) { return "Student ID must be greater than 0."; }

            if (s.Name == null || s.Name.Trim() == "")
            { return "Please enter the student's name."; }

            if (s.Username == null || s.Username.Trim() == "")
            { return "Please enter a username."; }

            if (s.Password == null || s.Password.Trim() == "" || s.Password.Length < 4)
            { return "Password must be at least 4 characters long."; }

            if (!s.Email.Contains("@") || !s.Email.Contains("."))
            {
                return "Please enter a valid email address.";
            }

            if (!MarksOk(s.Marks1) || !MarksOk(s.Marks2) || !MarksOk(s.Marks3))
            { return "Marks must be between 0 and 100."; }

            if (s.Attendance < 0 || s.Attendance > 100)
                return "Attendance must be between 0 and 100.";

            return "";
        }

        private bool MarksOk(int m)
        {
            return m >= 0 && m <= 100;
        }

        public Student Login(string username, string password)
        {
            if (username == null || username.Trim() == "" ||
                password == null || password == "")
            {
                return null;
            }

            foreach (Student s in students)
            {
                if (s.Username.ToLower() == username.Trim().ToLower()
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

        public Student SearchByName(string name)
        {
            foreach (Student s in students)
            {
                if (s.Name.ToLower() == name.Trim().ToLower())
                {
                    return s;
                }
            }

            return null;
        }

        public bool UpdateMarks(int id, int m1, int m2, int m3, out string error)
        {
            error = "";
            Student s = FindById(id);
            if (s == null) { error = "Stu isn't found"; return false; }
            if (!MarksOk(m1) || !MarksOk(m2) || !MarksOk(m3))
            {
                error = "This must be 0 => m <= 100";
                return false;
            }

            s.Marks1 = m1;
            s.Marks2 = m2;
            s.Marks3 = m3;
            s.Gpa = CalculateGpaFromMarks(m1, m2, m3);
            dal.SaveStudents(students);
            return true;
        }

        public bool DeleteStudent(int id)
        {
            Student s = FindById(id);
            if (s == null) return false;

            students.Remove(s);
            dal.SaveStudents(students);
            return true;
        }

        // Original remains unchanged return a new list.
        public List<Student> SortByGpa()
        {
            List<Student> sortedStudents = new List<Student>(students);

            sortedStudents.Sort((a, b) => b.Gpa.CompareTo(a.Gpa));

            return sortedStudents;
        }

        public List<Student> SearchList(string text)
        {
            List<Student> result = new List<Student>();

            text = text.Trim().ToLower();

            foreach (Student s in students)
            {
                if (s.Name.ToLower() == text || s.Username.ToLower() == text)
                {
                    result.Add(s);
                }
            }

            return result;
        }

        public List<Student> FilterByGpa(float gpa, bool above)
        {
            List<Student> result = new List<Student>();

            foreach (Student s in students)
            {
                if (above && s.Gpa >= gpa)
                {
                    result.Add(s);
                }
                else if (!above && s.Gpa <= gpa)
                {
                    result.Add(s);
                }
            }

            return result;
        }

        public int GetTotalStudents()
        {
            return students.Count;
        }

        public float GetAverageGpa()
        {
            if (students.Count == 0)
            {
                return 0;
            }

            float total = 0;

            foreach (Student s in students)
            {
                total += s.Gpa;
            }

            return total / students.Count;
        }

        public bool UnregisterSubject(int studentId, int subjectNumber)
        {
            Student s = FindById(studentId);
            if (s == null) return false;

            if (subjectNumber == 1) s.Subject1 = "-";
            else if (subjectNumber == 2) s.Subject2 = "-";
            else if (subjectNumber == 3) s.Subject3 = "-";
            else return false;

            dal.SaveStudents(students);
            return true;
        }

        public float CalculateGpaFromMarks(float m1, float m2, float m3)
        {
            float weighted = (m1 * 0.35f) + (m2 * 0.3f) + (m3 * 0.35f);

            if (weighted > 75)
            {
                return 4.0f;
            }
            else if (weighted > 60)
            {
                return 3.5f;
            }
            else if (weighted > 50)
            {
                return 3.0f;
            }
            else if (weighted > 40)
            {
                return 2.5f;
            }
            else if (weighted > 30)
            {
                return 2.0f;
            }
            else
            {
                return 0.0f;
            }
        }
    }
}