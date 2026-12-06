using System.Collections.Generic;
using LMS.DAL;

namespace LMS.BL
{
    public class FeedbackBL
    {
        private List<string> feedback;
        private FeedbackDAL dal = new FeedbackDAL();

        public FeedbackBL()
        {
            feedback = dal.LoadFeedback();
        }

        public bool SubmitFeedback(string studentName, string text)
        {
            if (text == null || text.Trim() == "")
            {
                return false;
            }

            string entry = studentName + ": " + text.Trim();
            if (!dal.AddFeedback(entry)) return false;

            feedback.Add(entry);
            return true;
        }

        public List<string> GetFeedback()
        {
            return feedback;
        }
    }
}