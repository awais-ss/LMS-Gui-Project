namespace LMS_Gui
{
    partial class frmProfessor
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
            profop8 = new Button();
            profop2 = new Button();
            profop7 = new Button();
            profop6 = new Button();
            profop5 = new Button();
            profop4 = new Button();
            profop3 = new Button();
            profop1 = new Button();
            profheader = new Label();
            countSTuLbl = new Label();
            count = new Label();
            SuspendLayout();
            // 
            // profop8
            // 
            profop8.BackColor = Color.Red;
            profop8.Font = new Font("Segoe UI Emoji", 10F, FontStyle.Bold);
            profop8.Location = new Point(460, 402);
            profop8.Name = "profop8";
            profop8.Size = new Size(59, 36);
            profop8.TabIndex = 22;
            profop8.Text = "Exit";
            profop8.TextAlign = ContentAlignment.TopLeft;
            profop8.UseVisualStyleBackColor = false;
            // 
            // profop2
            // 
            profop2.Font = new Font("Segoe UI Emoji", 10F, FontStyle.Bold);
            profop2.Location = new Point(264, 128);
            profop2.Name = "profop2";
            profop2.Size = new Size(255, 36);
            profop2.TabIndex = 21;
            profop2.Text = "View Students";
            profop2.TextAlign = ContentAlignment.TopLeft;
            profop2.UseVisualStyleBackColor = true;
            // 
            // profop7
            // 
            profop7.Font = new Font("Segoe UI Emoji", 10F, FontStyle.Bold);
            profop7.Location = new Point(264, 323);
            profop7.Name = "profop7";
            profop7.Size = new Size(255, 36);
            profop7.TabIndex = 20;
            profop7.Text = "View Suggestions";
            profop7.TextAlign = ContentAlignment.TopLeft;
            profop7.UseVisualStyleBackColor = true;
            // 
            // profop6
            // 
            profop6.Font = new Font("Segoe UI Emoji", 10F, FontStyle.Bold);
            profop6.Location = new Point(264, 284);
            profop6.Name = "profop6";
            profop6.Size = new Size(255, 36);
            profop6.TabIndex = 19;
            profop6.Text = "Post Announcement";
            profop6.TextAlign = ContentAlignment.TopLeft;
            profop6.UseVisualStyleBackColor = true;
            // 
            // profop5
            // 
            profop5.Font = new Font("Segoe UI Emoji", 10F, FontStyle.Bold);
            profop5.Location = new Point(264, 245);
            profop5.Name = "profop5";
            profop5.Size = new Size(255, 36);
            profop5.TabIndex = 18;
            profop5.Text = "Search Student";
            profop5.TextAlign = ContentAlignment.TopLeft;
            profop5.UseVisualStyleBackColor = true;
            // 
            // profop4
            // 
            profop4.Font = new Font("Segoe UI Emoji", 10F, FontStyle.Bold);
            profop4.Location = new Point(264, 206);
            profop4.Name = "profop4";
            profop4.Size = new Size(255, 36);
            profop4.TabIndex = 17;
            profop4.Text = "GPA Base Data";
            profop4.TextAlign = ContentAlignment.TopLeft;
            profop4.UseVisualStyleBackColor = true;
            // 
            // profop3
            // 
            profop3.Font = new Font("Segoe UI Emoji", 10F, FontStyle.Bold);
            profop3.Location = new Point(264, 167);
            profop3.Name = "profop3";
            profop3.Size = new Size(255, 36);
            profop3.TabIndex = 16;
            profop3.Text = "Update Marks";
            profop3.TextAlign = ContentAlignment.TopLeft;
            profop3.UseVisualStyleBackColor = true;
            // 
            // profop1
            // 
            profop1.Font = new Font("Segoe UI Emoji", 10F, FontStyle.Bold);
            profop1.Location = new Point(264, 89);
            profop1.Name = "profop1";
            profop1.Size = new Size(255, 36);
            profop1.TabIndex = 15;
            profop1.Text = "Register New Student";
            profop1.TextAlign = ContentAlignment.TopLeft;
            profop1.UseVisualStyleBackColor = true;
            // 
            // profheader
            // 
            profheader.BackColor = Color.White;
            profheader.Font = new Font("Showcard Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            profheader.Location = new Point(194, 9);
            profheader.Name = "profheader";
            profheader.Size = new Size(413, 53);
            profheader.TabIndex = 14;
            profheader.Text = "Professor DashBoard";
            profheader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // countSTuLbl
            // 
            countSTuLbl.BackColor = SystemColors.ButtonFace;
            countSTuLbl.Font = new Font("Segoe UI Emoji", 10F, FontStyle.Bold);
            countSTuLbl.Location = new Point(264, 366);
            countSTuLbl.Name = "countSTuLbl";
            countSTuLbl.Size = new Size(255, 33);
            countSTuLbl.TabIndex = 24;
            countSTuLbl.Text = "Total Students:";
            // 
            // count
            // 
            count.BackColor = SystemColors.ButtonFace;
            count.ForeColor = SystemColors.ActiveCaptionText;
            count.Location = new Point(423, 366);
            count.Name = "count";
            count.Size = new Size(84, 33);
            count.TabIndex = 25;
            // 
            // ProfDashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(808, 461);
            Controls.Add(count);
            Controls.Add(countSTuLbl);
            Controls.Add(profop8);
            Controls.Add(profop2);
            Controls.Add(profop7);
            Controls.Add(profop6);
            Controls.Add(profop5);
            Controls.Add(profop4);
            Controls.Add(profop3);
            Controls.Add(profop1);
            Controls.Add(profheader);
            Name = "ProfDashboard";
            Text = "ProfDashboard";
            ResumeLayout(false);
        }

        #endregion

        private Button profop8;
        private Button profop2;
        private Button profop7;
        private Button profop6;
        private Button profop5;
        private Button profop4;
        private Button profop3;
        private Button profop1;
        private Label profheader;
        private Label countSTuLbl;
        private Label count;
    }
}