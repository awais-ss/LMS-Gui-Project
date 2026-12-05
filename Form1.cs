namespace LMS_Gui
{
    public partial class page : Form
    {
        public page()
        {
            InitializeComponent();
            this.BackColor = ColorTranslator.FromHtml("#ab7441");
            adminBtn.BackColor = ColorTranslator.FromHtml("#ab7441");
            userBtn.BackColor = ColorTranslator.FromHtml("#ab7441");
            exitBtn.BackColor = ColorTranslator.FromHtml("#ab7441");
        }

        private void userBtn_Click(object sender, EventArgs e)
        {
            UserDashboard dashboard = new UserDashboard();

            dashboard.Show();

            this.Hide();
        }

    }
}
