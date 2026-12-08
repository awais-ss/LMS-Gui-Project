using LMS.BL;
using LMS.ML;
using System;
using System.Windows.Forms;

namespace LMS_Gui
{
    public partial class frmStudentdashboard : Form
    {
        // the login form puts the student here before opening this form
        public static Student LoggedInStudent;

        private StudentBL studentBL;
        private AnnouncementBL announcementBL;
        private FeedbackBL feedbackBL;

        // the student who is using this screen right now
        private Student me;

        // controls found by code, so no Designer names are needed
        private ListBox announcementBox;
        private Button sub1Button;
        private Button sub2Button;
        private Button sub3Button;

        public frmStudentdashboard()
        {
            InitializeComponent();

            announcementBox = FindListBox(this);
            sub1Button = FindButton(this, "Subject 1");
            sub2Button = FindButton(this, "Subject 2");
            sub3Button = FindButton(this, "Subject 3");

            this.Load += frmStudentdashboard_Load;

            // all three unregister buttons are wired here
            sub1Button.Click += (s, e) => Unregister(1);
            sub2Button.Click += (s, e) => Unregister(2);
            sub3Button.Click += (s, e) => Unregister(3);

            fbtextbox1.PlaceholderText = "Write FeedBack";
        }

        // looks through the form (and the boxes inside it) for the first ListBox
        private ListBox FindListBox(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is ListBox) return (ListBox)c;
                ListBox inner = FindListBox(c);
                if (inner != null) return inner;
            }
            return null;
        }

        // looks through the form for a button with this exact text
        private Button FindButton(Control parent, string text)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Button && c.Text.Trim() == text) return (Button)c;
                Button inner = FindButton(c, text);
                if (inner != null) return inner;
            }
            return null;
        }

        // runs once when the form opens
        private void frmStudentdashboard_Load(object sender, EventArgs e)
        {
            try
            {
                studentBL = new StudentBL();
                announcementBL = new AnnouncementBL();
                feedbackBL = new FeedbackBL();

                me = studentBL.FindById(LoggedInStudent.Id);
                if (me == null)
                {
                    MessageBox.Show("Student record not found.");
                    this.Close();
                    return;
                }

                ShowMyInfo();
                LoadAnnouncements();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load data: " + ex.Message);
            }
        }

        // fills the labels and the unregister buttons
        private void ShowMyInfo()
        {
            // username shown as the title of the info box, like ALI123
            groupBoxStu.Text = me.Username.ToUpper();

            unlbl.Text = me.Username;
            albl1.Text = me.Name;
            albl2.Text = me.Gpa.ToString();
            albl3.Text = me.Subject1;
            albl4.Text = me.Subject2;
            albl5.Text = me.Subject3;
            albl6.Text = me.Attendance + "%";

            sub1Button.Text = me.Subject1;
            sub2Button.Text = me.Subject2;
            sub3Button.Text = me.Subject3;
            sub1Button.Enabled = me.Subject1 != "-";
            sub2Button.Enabled = me.Subject2 != "-";
            sub3Button.Enabled = me.Subject3 != "-";
        }

        // fills the announcements list box
        private void LoadAnnouncements()
        {
            announcementBox.Items.Clear();
            foreach (string a in announcementBL.GetAnnouncements())
            {
                announcementBox.Items.Add(a);
            }
        }

        // one method does the unregister work for all three buttons
        private void Unregister(int subjectNumber)
        {
            try
            {
                DialogResult answer = MessageBox.Show("Do you really want to unregister this subject?",
                                                      "Confirm", MessageBoxButtons.YesNo);
                if (answer != DialogResult.Yes) return;

                if (!studentBL.UnregisterSubject(me.Id, subjectNumber))
                {
                    MessageBox.Show("Could not unregister the subject.");
                    return;
                }

                ShowMyInfo();
                MessageBox.Show("Subject unregistered.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong: " + ex.Message);
            }
        }

        // post feedback button
        private void annbutton1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!feedbackBL.SubmitFeedback(me.Name, fbtextbox1.Text))
                {
                    MessageBox.Show("Feedback cannot be empty.");
                    return;
                }

                fbtextbox1.Clear();
                MessageBox.Show("Feedback submitted.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not submit: " + ex.Message);
            }
        }

        // the handlers below are still connected in the Designer, so they stay (empty)
        private void button2_Click(object sender, EventArgs e) { }
        private void Feedbacks_SelectedIndexChanged(object sender, EventArgs e) { }
        private void groupBoxStu_Enter(object sender, EventArgs e) { }
        private void unlbl_Click(object sender, EventArgs e) { }
        private void albl1_Click(object sender, EventArgs e) { }
        private void albl2_Click(object sender, EventArgs e) { }
        private void albl3_Click(object sender, EventArgs e) { }
        private void albl4_Click(object sender, EventArgs e) { }
        private void albl5_Click(object sender, EventArgs e) { }
        private void albl6_Click(object sender, EventArgs e) { }
        private void fbtextbox1_TextChanged(object sender, EventArgs e) { }
    }
}