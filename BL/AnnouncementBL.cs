using System.Collections.Generic;
using LMS.DAL;

namespace LMS.BL
{
    public class AnnouncementBL
    {
        private List<string> announcements;
        private AnnouncementDAL dal = new AnnouncementDAL();

        public AnnouncementBL()
        {
            announcements = dal.LoadAnnouncements();
        }

        public bool PostAnnouncement(string text)
        {
            if (text == null || text.Trim() == "")
            {
                return false;
            }

            announcements.Add(text.Trim());
            dal.SaveAnnouncements(announcements);
            return true;
        }

        public List<string> GetAnnouncements()
        {
            return announcements;
        }
    }
}