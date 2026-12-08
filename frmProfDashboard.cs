using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using LMS.BL;
using LMS.ML;

namespace LMS_Gui
{
    public partial class frmProfDashboard : Form
    {
        // these three talk to the database through the BL layer
        private StudentBL studentBL;
        private AnnouncementBL announcementBL;
        private FeedbackBL feedbackBL;

        public frmProfDashboard()
        {
            InitializeComponent();

            // run our own code when the form opens and when a grid row is clicked
            this.Load += frmProfDashboard_Load;
            psdataGridView.CellClick += psdataGridView_CellClick;

            // grid is only for viewing, so no editing or adding rows
            psdataGridView.ReadOnly = true;
            psdataGridView.AllowUserToAddRows = false;
            psdataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            psdataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            textBox1.PlaceholderText = "Search by name or username";
        }

        // runs once when the form opens: load everything from the database
        private void frmProfDashboard_Load(object sender, EventArgs e)
        {
            try
            {
                studentBL = new StudentBL();
                announcementBL = new AnnouncementBL();
                feedbackBL = new FeedbackBL();

                ShowStudents(studentBL.GetAllStudents());
                LoadFeedbacks();
                ClearDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load data: " + ex.Message);
            }
        }

        // fills the grid. Password is left out on purpose
        private void ShowStudents(List<Student> list)
        {
            psdataGridView.DataSource = null;
            psdataGridView.DataSource = list.Select(s => new
            {
                s.Id,                         
                s.Name,
                s.Gpa,
                Sub1 = s.Subject1,
                Sub2 = s.Subject2,
                Sub3 = s.Subject3,
                Att = s.Attendance
            }).ToList();
        }

        // fills the feedback list box
        private void LoadFeedbacks()
        {
            Feedbacks.Items.Clear();
            foreach (string f in feedbackBL.GetFeedback())
            {
                Feedbacks.Items.Add(f);
            }
        }

        // puts one student's info into the detail labels
        private void ShowDetails(Student s)
        {
            albl1.Text = s.Name;
            albl2.Text = s.Gpa.ToString();
            albl3.Text = s.Subject1 + " (" + s.Marks1 + ")";
            albl4.Text = s.Subject2 + " (" + s.Marks2 + ")";
            albl5.Text = s.Subject3 + " (" + s.Marks3 + ")";
            albl6.Text = s.Attendance + "%";
        }

        // resets the detail labels
        private void ClearDetails()
        {
            albl1.Text = "(00)";
            albl2.Text = "(00)";
            albl3.Text = "(00)";
            albl4.Text = "(00)";
            albl5.Text = "(00)";
            albl6.Text = "(00)";
        }

        // search button: empty box shows everyone, otherwise filter by name/username
        private void btn1_Click(object sender, EventArgs e)
        {
            try
            {
                string text = textBox1.Text.Trim();

                if (text == "")
                {
                    ShowStudents(studentBL.GetAllStudents());
                    ClearDetails();
                    return;
                }

                List<Student> found = studentBL.SearchList(text);
                ShowStudents(found);

                if (found.Count == 0)
                {
                    ClearDetails();
                    MessageBox.Show("No student found.");
                }
                else
                {
                    ShowDetails(found[0]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed: " + ex.Message);
            }
        }

        // clicking a grid row shows that student's details
        private void psdataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;   // header row clicked

                int id = Convert.ToInt32(psdataGridView.Rows[e.RowIndex].Cells["Id"].Value);
                Student s = studentBL.FindById(id);
                if (s != null) ShowDetails(s);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not show details: " + ex.Message);
            }
        }

        // post announcement button
        private void annbutton1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!announcementBL.PostAnnouncement(anntextbox1.Text))
                {
                    MessageBox.Show("Announcement cannot be empty.");
                    return;
                }

                anntextbox1.Clear();
                MessageBox.Show("Announcement posted.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not post: " + ex.Message);
            }
        }

        // the handlers below are still connected in the Designer, so they stay (empty)
        private void psdataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void albl1_Click(object sender, EventArgs e) { }
        private void albl2_Click(object sender, EventArgs e) { }
        private void albl3_Click(object sender, EventArgs e) { }
        private void albl4_Click(object sender, EventArgs e) { }
        private void albl5_Click(object sender, EventArgs e) { }
        private void albl6_Click(object sender, EventArgs e) { }
        private void Feedbacks_SelectedIndexChanged(object sender, EventArgs e) { }
        private void anntextbox1_TextChanged(object sender, EventArgs e) { }
    }
}