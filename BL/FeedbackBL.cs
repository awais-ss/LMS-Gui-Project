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

            feedback.Add(studentName + ": " + text.Trim());
            dal.SaveFeedback(feedback);
            return true;
        }

        public List<string> GetFeedback()
        {
            return feedback;
        }
    }
}