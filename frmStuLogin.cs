using System;
using System.Windows.Forms;
using LMS.BL;
using LMS.ML;

namespace LMS_Gui
{
    public partial class frmStuLogin : Form
    {
        private Form parent;
        private StudentBL studentBL;

        public frmStuLogin(Form parent)
        {
            InitializeComponent();
            this.parent = parent;

            // when this form closes, bring the first screen back
            this.FormClosed += (s, e) => parent.Show();

            stuusername.PlaceholderText = "Enter Username";
            stupass.PlaceholderText = "Enter Password";
            stupass.PasswordChar = '*';

            // Enter key presses the login button
            this.AcceptButton = lgnBtn;

            // no textbox gets the cursor when the form opens
            this.Shown += (s, e) => this.ActiveControl = null;
        }

        private void lgnBtn_Click(object sender, EventArgs e)
        {
            try
            {
                // created here so a database problem is caught below
                if (studentBL == null) studentBL = new StudentBL();

                Student student = studentBL.Login(stuusername.Text, stupass.Text);

                if (student == null)
                {
                    MessageBox.Show("Wrong username or password.");
                    stupass.Clear();
                    return;
                }

                // hand the logged-in student to the dashboard
                frmStudentdashboard.LoggedInStudent = student;

                frmStudentdashboard dash = new frmStudentdashboard();
                dash.FormClosed += (s, args) => this.Close();
                dash.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong: " + ex.Message);
            }
        }

        // kept because the Designer still points to them
        private void stuheader_Click(object sender, EventArgs e) { }
        private void stuusername_TextChanged(object sender, EventArgs e) { }
        private void stupass_TextChanged(object sender, EventArgs e) { }
    }
}