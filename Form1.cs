namespace LMS_Gui
{
    public partial class page : Form
    {
        public page()
        {
            InitializeComponent();
        }

        private void adminBtn_Click(object sender, EventArgs e)
        {
            frmProfLogin login = new frmProfLogin();
            login.Show();
            this.Hide();
        }

        private void userBtn_Click(object sender, EventArgs e)
        {
            frmStudentdashboard login = new frmStudentdashboard();
            login.Show();
            this.Hide();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
