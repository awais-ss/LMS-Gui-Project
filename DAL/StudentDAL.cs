using System;
using System.Collections.Generic;
using System.IO;
using LMS.ML;

namespace LMS.DAL
{
    public class StudentDAL
    {
        private readonly string filePath = "students.txt";

        public void SaveStudents(List<Student> students)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(filePath, false))
                {
                    foreach (Student s in students)
                    {
                        string studentData = $"{s.Id}|{s.Name}|{s.Username}|{s.Password}|{s.Email}|{s.Subject1}|{s.Subject2}|{s.Subject3}|{s.Marks1}|{s.Marks2}|{s.Marks3}|{s.Attendance}|{s.Gpa}";

                        sw.WriteLine(studentData);
                    }
                }
            }
            catch (IOException ex)
            {
                throw new Exception("Unable to save the student file" + ex.Message);
            }
        }

        public List<Student> LoadStudents()
        {
            List<Student> students = new List<Student>();
            if (!File.Exists(filePath)) return students;

            try
            {
                using (StreamReader sr = new StreamReader(filePath))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        if (line.Trim() == "") continue;

                        string[] p = line.Split('|');
                        Student s = new Student(
                            int.Parse(p[0]), p[1], p[2], p[3], p[4],
                            p[5], p[6], p[7],
                            int.Parse(p[8]), int.Parse(p[9]), int.Parse(p[10]),
                            float.Parse(p[11]), float.Parse(p[12]));
                        students.Add(s);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Unable to load students: " + ex.Message);
            }
            return students;
        }
    }
}