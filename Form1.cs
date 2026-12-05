namespace LMS_Gui
{
    public partial class page : Form
    {
        public page()
        {
            InitializeComponent();
}

        private void userBtn_Click(object sender, EventArgs e)
        {
            frmStudent dashboard = new frmStudent();

            dashboard.Show();

            this.Hide();
        }
    }
}
