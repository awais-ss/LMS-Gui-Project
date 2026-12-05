using System;
using System.Collections.Generic;
using System.IO;

namespace LMS.DAL
{
    public class FeedbackDAL
    {
        private readonly string filePath = "feedback.txt";

        public void SaveFeedback(List<string> list)
        {
            try
            {
                File.WriteAllLines(filePath, list);
            }
            catch (IOException ex)
            {
                throw new Exception("FeedBack didn 't saved: " + ex.Message);
            }
        }

        public List<string> LoadFeedback()
        {
            try
            {
                if (!File.Exists(filePath)) return new List<string>();
                return new List<string>(File.ReadAllLines(filePath));
            }
            catch (IOException ex)
            {
                throw new Exception("Can't read feedback: " + ex.Message);
            }
        }
    }
}