using System;
using System.Windows.Forms;
using LMS.BL;

namespace LMS_Gui
{
    public partial class frmProfLogin : Form
    {
        private ProfessorBL profBL = new ProfessorBL();

        public frmProfLogin()
        {
            InitializeComponent();

            // Enter key presses the login button
            this.AcceptButton = lgnBtn;
        }

        private void lgnBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (!profBL.Login(profusername.Text, profpass.Text))
                {
                    MessageBox.Show("Wrong username or password.");
                    profpass.Clear();
                    return;
                }

                frmProfDashboard dash = new frmProfDashboard();
                dash.FormClosed += (s, args) => this.Close();
                dash.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong: " + ex.Message);
            }
        }

        // keep these two, the Designer still points to them
        private void profusername_TextChanged(object sender, EventArgs e) { }
        private void profpass_TextChanged(object sender, EventArgs e) { }
    }
}