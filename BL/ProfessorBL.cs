namespace LMS.BL
{
    public class ProfessorBL
    {
        private const string ProfUsername = "a";
        private const string ProfPassword = "a";

        public bool Login(string username, string password)
        {
            if (username == null || password == null) return false;
            bool condition = (username.Trim() == ProfUsername && password == ProfPassword);
            return condition;
        }
    }
}