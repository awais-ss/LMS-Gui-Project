namespace LMS_Gui
{
    partial class page
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            header = new Label();
            RoleLbl = new Label();
            adminBtn = new Button();
            userBtn = new Button();
            exitBtn = new Button();
            SuspendLayout();
            // 
            // header
            // 
            header.BackColor = SystemColors.ButtonHighlight;
            header.BorderStyle = BorderStyle.FixedSingle;
            header.Font = new Font("Showcard Gothic", 12F, FontStyle.Bold);
            header.ForeColor = SystemColors.ActiveCaptionText;
            header.Location = new Point(241, 20);
            header.Name = "header";
            header.Size = new Size(315, 48);
            header.TabIndex = 0;
            header.Text = "LMS GUI";
            header.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // RoleLbl
            // 
            RoleLbl.BackColor = SystemColors.ButtonFace;
            RoleLbl.BorderStyle = BorderStyle.FixedSingle;
            RoleLbl.Font = new Font("Showcard Gothic", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RoleLbl.ForeColor = SystemColors.ActiveCaptionText;
            RoleLbl.Location = new Point(253, 86);
            RoleLbl.Name = "RoleLbl";
            RoleLbl.Size = new Size(284, 38);
            RoleLbl.TabIndex = 1;
            RoleLbl.Text = "Select Your Role";
            RoleLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // adminBtn
            // 
            adminBtn.BackColor = SystemColors.ButtonFace;
            adminBtn.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold);
            adminBtn.ForeColor = SystemColors.ActiveCaptionText;
            adminBtn.Location = new Point(253, 189);
            adminBtn.Name = "adminBtn";
            adminBtn.Size = new Size(284, 49);
            adminBtn.TabIndex = 2;
            adminBtn.Text = "Admin";
            adminBtn.UseVisualStyleBackColor = false;
            adminBtn.Click += adminBtn_Click;
            // 
            // userBtn
            // 
            userBtn.BackColor = SystemColors.ButtonFace;
            userBtn.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold);
            userBtn.ForeColor = SystemColors.ActiveCaptionText;
            userBtn.Location = new Point(253, 263);
            userBtn.Name = "userBtn";
            userBtn.Size = new Size(284, 49);
            userBtn.TabIndex = 5;
            userBtn.Text = "Student";
            userBtn.UseVisualStyleBackColor = false;
            userBtn.Click += userBtn_Click;
            // 
            // exitBtn
            // 
            exitBtn.BackColor = Color.Red;
            exitBtn.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold);
            exitBtn.ForeColor = SystemColors.ActiveCaptionText;
            exitBtn.Location = new Point(253, 334);
            exitBtn.Name = "exitBtn";
            exitBtn.Size = new Size(284, 49);
            exitBtn.TabIndex = 6;
            exitBtn.Text = "Exit";
            exitBtn.UseVisualStyleBackColor = false;
            exitBtn.Click += exitBtn_Click;
            // 
            // page
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(815, 450);
            Controls.Add(exitBtn);
            Controls.Add(userBtn);
            Controls.Add(adminBtn);
            Controls.Add(RoleLbl);
            Controls.Add(header);
            ForeColor = SystemColors.ButtonFace;
            Name = "page";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Label header;
        private Label RoleLbl;
        private Button adminBtn;
        private Button userBtn;
        private Button exitBtn;
    }
}
