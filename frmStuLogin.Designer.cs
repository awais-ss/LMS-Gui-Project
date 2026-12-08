namespace LMS_Gui
{
    partial class frmStuLogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            stuheader = new Label();
            lgnBtn = new Button();
            stupass = new TextBox();
            stuusername = new TextBox();
            SuspendLayout();
            // 
            // stuheader
            // 
            stuheader.BackColor = SystemColors.ButtonFace;
            stuheader.Font = new Font("Showcard Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            stuheader.ForeColor = SystemColors.ActiveCaptionText;
            stuheader.Location = new Point(236, 90);
            stuheader.Name = "stuheader";
            stuheader.Size = new Size(354, 34);
            stuheader.TabIndex = 7;
            stuheader.Text = "Welcome to Student Login Page";
            stuheader.TextAlign = ContentAlignment.MiddleCenter;
            stuheader.Click += stuheader_Click;
            // 
            // lgnBtn
            // 
            lgnBtn.Location = new Point(438, 332);
            lgnBtn.Name = "lgnBtn";
            lgnBtn.Size = new Size(121, 35);
            lgnBtn.TabIndex = 6;
            lgnBtn.Text = "Login";
            lgnBtn.UseVisualStyleBackColor = true;
            lgnBtn.Click += lgnBtn_Click;
            // 
            // stupass
            // 
            stupass.BackColor = SystemColors.Menu;
            stupass.Location = new Point(257, 273);
            stupass.Name = "stupass";
            stupass.PlaceholderText = "Enter Password";
            stupass.Size = new Size(302, 31);
            stupass.TabIndex = 5;
            stupass.TextChanged += stupass_TextChanged;
            // 
            // stuusername
            // 
            stuusername.BackColor = SystemColors.Menu;
            stuusername.Location = new Point(257, 203);
            stuusername.Name = "stuusername";
            stuusername.PlaceholderText = "Enter Username ";
            stuusername.Size = new Size(302, 31);
            stuusername.TabIndex = 4;
            stuusername.TextChanged += stuusername_TextChanged;
            // 
            // frmStuLogin
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(800, 450);
            Controls.Add(stuheader);
            Controls.Add(lgnBtn);
            Controls.Add(stupass);
            Controls.Add(stuusername);
            Name = "frmStuLogin";
            Text = "frmStuLogin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label stuheader;
        private Button lgnBtn;
        private TextBox stupass;
        private TextBox stuusername;
    }
}