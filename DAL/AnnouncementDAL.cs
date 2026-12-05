using System;
using System.Collections.Generic;
using System.IO;

namespace LMS.DAL
{
    public class AnnouncementDAL
    {
        private readonly string filePath = "announcements.txt";

        public void SaveAnnouncements(List<string> list)
        {
            try
            {
                File.WriteAllLines(filePath, list);
            }
            catch (IOException ex)
            {
                throw new Exception("Didnt save announcement: " + ex.Message);
            }
        }

        public List<string> LoadAnnouncements()
        {
            try
            {
                if (!File.Exists(filePath)) return new List<string>();
                return new List<string>(File.ReadAllLines(filePath));
            }
            catch (IOException ex)
            {
                throw new Exception("Announcements read nahi hue: " + ex.Message);
            }
        }
    }
}