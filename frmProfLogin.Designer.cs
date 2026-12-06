namespace LMS_Gui
{
    partial class frmProfLogin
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
            profusername = new TextBox();
            profpass = new TextBox();
            lgnBtn = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // profusername
            // 
            profusername.BackColor = SystemColors.Menu;
            profusername.Location = new Point(199, 199);
            profusername.Name = "profusername";
            profusername.PlaceholderText = "Enter Username ";
            profusername.Size = new Size(302, 31);
            profusername.TabIndex = 0;
            profusername.TextChanged += profusername_TextChanged;
            // 
            // profpass
            // 
            profpass.BackColor = SystemColors.Menu;
            profpass.Location = new Point(199, 269);
            profpass.Name = "profpass";
            profpass.PlaceholderText = "Enter Password";
            profpass.Size = new Size(302, 31);
            profpass.TabIndex = 1;
            profpass.TextChanged += profpass_TextChanged;
            // 
            // lgnBtn
            // 
            lgnBtn.Location = new Point(380, 328);
            lgnBtn.Name = "lgnBtn";
            lgnBtn.Size = new Size(121, 35);
            lgnBtn.TabIndex = 2;
            lgnBtn.Text = "Login";
            lgnBtn.UseVisualStyleBackColor = true;
            lgnBtn.Click += lgnBtn_Click;
            // 
            // label1
            // 
            label1.BackColor = SystemColors.ButtonFace;
            label1.Font = new Font("Showcard Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(174, 85);
            label1.Name = "label1";
            label1.Size = new Size(354, 34);
            label1.TabIndex = 3;
            label1.Text = "Welcome to Admin Login Page";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frmProfLogin
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(lgnBtn);
            Controls.Add(profpass);
            Controls.Add(profusername);
            Name = "frmProfLogin";
            Text = "frmProfLogin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox profusername;
        private TextBox profpass;
        private Button lgnBtn;
        private Label label1;
    }
}