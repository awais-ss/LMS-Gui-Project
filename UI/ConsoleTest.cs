using System;
using System.Collections.Generic;
using LMS.BL;
using LMS.ML;

namespace LMS.UI
{
    public class ConsoleTest
    {
        private StudentBL studentBL = new StudentBL();
        private ProfessorBL profBL = new ProfessorBL();
        private AnnouncementBL annBL = new AnnouncementBL();
        private FeedbackBL fbBL = new FeedbackBL();

        public void Run()
        {
            int choice = -1;
            while (choice != 0)
            {
                Console.Clear();
                Console.WriteLine("1. Professor Login\n2. Student Login\n0. Exit");
                Console.Write("Choice: ");
                int.TryParse(Console.ReadLine(), out choice);

                try
                {
                    if (choice == 1) ProfessorLogin();
                    else if (choice == 2) StudentLogin();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("ERROR: " + ex.Message);
                    Console.ReadKey();
                }
            }
        }

        private void ProfessorLogin()
        {
            Console.Write("Username: ");
            string u = Console.ReadLine();
            Console.Write("Password: ");
            string p = Console.ReadLine();

            if (!profBL.Login(u, p))
            {
                Console.WriteLine("Wrong credentials!");
                Console.ReadKey();
                return;
            }

            int c = -1;
            while (c != 0)
            {
                Console.Clear();
                Console.WriteLine("1. Register Student\n2. View All\n3. Update Marks\n4. Delete\n5. Sort by GPA\n6. Search\n7. Post Announcement\n8. Read Feedback\n9. Average GPA\n0. Back");
                Console.Write("Choice: ");
                int.TryParse(Console.ReadLine(), out c);

                try
                {
                    switch (c)
                    {
                        case 1: Register(); break;
                        case 2: Show(studentBL.GetAllStudents()); break;
                        case 3: UpdateMarks(); break;
                        case 4:
                            Console.Write("ID: ");
                            int.TryParse(Console.ReadLine(), out int did);
                            Console.WriteLine(studentBL.DeleteStudent(did) ? "Deleted" : "Not found");
                            Console.ReadKey();
                            break;
                        case 5: Show(studentBL.SortByGpa()); break;
                        case 6:
                            Console.Write("Search: ");
                            Show(studentBL.SearchList(Console.ReadLine()));
                            break;
                        case 7:
                            Console.Write("Text: ");
                            Console.WriteLine(annBL.PostAnnouncement(Console.ReadLine()) ? "Posted" : "Empty text");
                            Console.ReadKey();
                            break;
                        case 8:
                            foreach (string f in fbBL.GetFeedback())
                            {
                                Console.WriteLine(f);

                            }
                            Console.ReadKey();
                            break;
                        case 9:
                            Console.WriteLine("Total: " + studentBL.GetTotalStudents() + " | Avg GPA: " + studentBL.GetAverageGpa());
                            Console.ReadKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("ERROR: " + ex.Message);
                    Console.ReadKey();
                }
            }
        }

        private void Register()
        {
            Student s = new Student();
            s.Id = ReadInt("ID: ");
            Console.Write("Name: "); s.Name = Console.ReadLine();
            Console.Write("Username: "); s.Username = Console.ReadLine();
            Console.Write("Password: "); s.Password = Console.ReadLine();
            Console.Write("Email: "); s.Email = Console.ReadLine();
            Console.Write("Subject 1: "); s.Subject1 = Console.ReadLine();
            Console.Write("Subject 2: "); s.Subject2 = Console.ReadLine();
            Console.Write("Subject 3: "); s.Subject3 = Console.ReadLine();
            s.Marks1 = ReadInt("Marks 1: ");
            s.Marks2 = ReadInt("Marks 2: ");
            s.Marks3 = ReadInt("Marks 3: ");
            float.TryParse(ReadText("Attendance: "), out float att);
            s.Attendance = att;

            if (studentBL.RegisterStudent(s, out string error))
                Console.WriteLine("Registered! GPA: " + s.Gpa);
            else
                Console.WriteLine("Failed: " + error);
            Console.ReadKey();
        }

        private void UpdateMarks()
        {
            int id = ReadInt("Student ID: ");
            int m1 = ReadInt("Marks 1: ");
            int m2 = ReadInt("Marks 2: ");
            int m3 = ReadInt("Marks 3: ");

            if (studentBL.UpdateMarks(id, m1, m2, m3, out string error))
                Console.WriteLine("Updated");
            else
                Console.WriteLine("Failed: " + error);
            Console.ReadKey();
        }

        private void StudentLogin()
        {
            Console.Write("Username: ");
            string u = Console.ReadLine();
            Console.Write("Password: ");
            string p = Console.ReadLine();

            Student s = studentBL.Login(u, p);
            if (s == null)
            {
                Console.WriteLine("Wrong username or password!");
                Console.ReadKey();
                return;
            }

            int c = -1;
            while (c != 0)
            {
                Console.Clear();
                Console.WriteLine("Welcome " + s.Name);
                Console.WriteLine("1. Profile\n2. Grades\n3. Attendance\n4. Announcements\n5. Unregister Subject\n6. Submit Feedback\n0. Logout");
                Console.Write("Choice: ");
                int.TryParse(Console.ReadLine(), out c);

                try
                {
                    switch (c)
                    {
                        case 1:
                            Console.WriteLine($"{s.Name} | {s.Username} | {s.Email} | GPA: {s.Gpa}");
                            Console.ReadKey();
                            break;
                        case 2:
                            Console.WriteLine(s.Subject1 + ": " + s.Marks1);
                            Console.WriteLine(s.Subject2 + ": " + s.Marks2);
                            Console.WriteLine(s.Subject3 + ": " + s.Marks3);
                            Console.ReadKey();
                            break;
                        case 3:
                            Console.WriteLine("Attendance: " + s.Attendance);
                            Console.ReadKey();
                            break;
                        case 4:
                            foreach (string a in annBL.GetAnnouncements()) Console.WriteLine(a);
                            Console.ReadKey();
                            break;
                        case 5:
                            int n = ReadInt("Subject number (1-3): ");
                            Console.WriteLine(studentBL.UnregisterSubject(s.Id, n) ? "Done" : "Invalid");
                            Console.ReadKey();
                            break;
                        case 6:
                            Console.Write("Feedback: ");
                            Console.WriteLine(fbBL.SubmitFeedback(s.Name, Console.ReadLine()) ? "Submitted" : "Empty");
                            Console.ReadKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("ERROR: " + ex.Message);
                    Console.ReadKey();
                }
            }
        }

        private void Show(List<Student> list)
        {
            Console.WriteLine("ID\tNAME\tUSER\tGPA\tATT");
            foreach (Student s in list)
                Console.WriteLine($"{s.Id}\t{s.Name}\t{s.Username}\t{s.Gpa}\t{s.Attendance}");
            Console.ReadKey();
        }

        private string ReadText(string msg)
        {
            Console.Write(msg);
            return Console.ReadLine();
        }

        private int ReadInt(string msg)
        {
            int.TryParse(ReadText(msg), out int v);
            return v;
        }
    }
}