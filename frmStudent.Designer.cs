namespace LMS_Gui
{
    partial class frmStudent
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
            userheader = new Label();
            userop1 = new Button();
            userop3 = new Button();
            userop4 = new Button();
            userop5 = new Button();
            userop6 = new Button();
            userop7 = new Button();
            userop2 = new Button();
            userop8 = new Button();
            SuspendLayout();
            // 
            // userheader
            // 
            userheader.BackColor = Color.White;
            userheader.Font = new Font("Showcard Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            userheader.Location = new Point(187, 22);
            userheader.Name = "userheader";
            userheader.Size = new Size(413, 53);
            userheader.TabIndex = 5;
            userheader.Text = "User DashBoard";
            userheader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // userop1
            // 
            userop1.Font = new Font("Segoe UI Emoji", 10F, FontStyle.Bold);
            userop1.Location = new Point(257, 103);
            userop1.Name = "userop1";
            userop1.Size = new Size(255, 36);
            userop1.TabIndex = 6;
            userop1.Text = "Info";
            userop1.TextAlign = ContentAlignment.TopLeft;
            userop1.UseVisualStyleBackColor = true;
            // 
            // userop3
            // 
            userop3.Font = new Font("Segoe UI Emoji", 10F, FontStyle.Bold);
            userop3.Location = new Point(257, 181);
            userop3.Name = "userop3";
            userop3.Size = new Size(255, 36);
            userop3.TabIndex = 7;
            userop3.Text = "Check Attendence";
            userop3.TextAlign = ContentAlignment.TopLeft;
            userop3.UseVisualStyleBackColor = true;
            // 
            // userop4
            // 
            userop4.Font = new Font("Segoe UI Emoji", 10F, FontStyle.Bold);
            userop4.Location = new Point(257, 220);
            userop4.Name = "userop4";
            userop4.Size = new Size(255, 36);
            userop4.TabIndex = 8;
            userop4.Text = "View Announcements";
            userop4.TextAlign = ContentAlignment.TopLeft;
            userop4.UseVisualStyleBackColor = true;
            // 
            // userop5
            // 
            userop5.Font = new Font("Segoe UI Emoji", 10F, FontStyle.Bold);
            userop5.Location = new Point(257, 259);
            userop5.Name = "userop5";
            userop5.Size = new Size(255, 36);
            userop5.TabIndex = 9;
            userop5.Text = "Unregister Subjects";
            userop5.TextAlign = ContentAlignment.TopLeft;
            userop5.UseVisualStyleBackColor = true;
            // 
            // userop6
            // 
            userop6.Font = new Font("Segoe UI Emoji", 10F, FontStyle.Bold);
            userop6.Location = new Point(257, 298);
            userop6.Name = "userop6";
            userop6.Size = new Size(255, 36);
            userop6.TabIndex = 10;
            userop6.Text = "Give Suggestions";
            userop6.TextAlign = ContentAlignment.TopLeft;
            userop6.UseVisualStyleBackColor = true;
            // 
            // userop7
            // 
            userop7.Font = new Font("Segoe UI Emoji", 10F, FontStyle.Bold);
            userop7.Location = new Point(257, 337);
            userop7.Name = "userop7";
            userop7.Size = new Size(255, 36);
            userop7.TabIndex = 11;
            userop7.Text = "Calculate GPA";
            userop7.TextAlign = ContentAlignment.TopLeft;
            userop7.UseVisualStyleBackColor = true;
            // 
            // userop2
            // 
            userop2.Font = new Font("Segoe UI Emoji", 10F, FontStyle.Bold);
            userop2.Location = new Point(257, 142);
            userop2.Name = "userop2";
            userop2.Size = new Size(255, 36);
            userop2.TabIndex = 12;
            userop2.Text = "Register Subjects";
            userop2.TextAlign = ContentAlignment.TopLeft;
            userop2.UseVisualStyleBackColor = true;
            // 
            // userop8
            // 
            userop8.BackColor = Color.Red;
            userop8.Font = new Font("Segoe UI Emoji", 10F, FontStyle.Bold);
            userop8.Location = new Point(419, 376);
            userop8.Name = "userop8";
            userop8.Size = new Size(93, 36);
            userop8.TabIndex = 13;
            userop8.Text = "Logout";
            userop8.TextAlign = ContentAlignment.TopLeft;
            userop8.UseVisualStyleBackColor = false;
            // 
            // frmStudent
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(800, 450);
            Controls.Add(userop8);
            Controls.Add(userop2);
            Controls.Add(userop7);
            Controls.Add(userop6);
            Controls.Add(userop5);
            Controls.Add(userop4);
            Controls.Add(userop3);
            Controls.Add(userop1);
            Controls.Add(userheader);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "frmStudent";
            Text = "UserDashboard";
            ResumeLayout(false);
        }

        #endregion

        private Label userheader;
        private Button userop1;
        private Button userop3;
        private Button userop4;
        private Button userop5;
        private Button userop6;
        private Button userop7;
        private Button userop2;
        private Button userop8;
    }
}