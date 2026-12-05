namespace LMS.ML
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }

        public string Subject1 { get; set; }
        public string Subject2 { get; set; }
        public string Subject3 { get; set; }

        public int Marks1 { get; set; }
        public int Marks2 { get; set; }
        public int Marks3 { get; set; }

        public float Attendance { get; set; }
        public float Gpa { get; set; }

        public Student()
        {
            Name = "";
            Username = "";
            Password = "";
            Email = "";
            Subject1 = "-";
            Subject2 = "-";
            Subject3 = "-";
        }

        public Student(int id, string name, string username, string password, string email,
                       string sub1, string sub2, string sub3,
                       int m1, int m2, int m3, float attendance, float gpa)
        {
            this.Id = id;
            this.Name = name;
            this.Username = username;
            this.Password = password;
            this.Email = email;
            this.Subject1 = sub1;
            this.Subject2 = sub2;
            this.Subject3 = sub3;
            this.Marks1 = m1;
            this.Marks2 = m2;
            this.Marks3 = m3;
            this.Attendance = attendance;
            this.Gpa = gpa;
        }
    }
}