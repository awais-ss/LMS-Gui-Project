namespace LMS_Gui
{
    partial class frmStudentdashboard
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
            header = new Label();
            groupBox1 = new GroupBox();
            annbutton1 = new Button();
            fbtextbox1 = new TextBox();
            fbnlbl1 = new Label();
            angroupbox1 = new GroupBox();
            Announcments = new ListBox();
            groupBoxStu = new GroupBox();
            unlbl = new Label();
            usernameLbl = new Label();
            albl1 = new Label();
            albl2 = new Label();
            albl3 = new Label();
            albl4 = new Label();
            albl5 = new Label();
            albl6 = new Label();
            lbl2 = new Label();
            lbl3 = new Label();
            lbl4 = new Label();
            lbl5 = new Label();
            lbl6 = new Label();
            lbl7 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            unrlbl = new Label();
            groupBox1.SuspendLayout();
            angroupbox1.SuspendLayout();
            groupBoxStu.SuspendLayout();
            SuspendLayout();
            // 
            // header
            // 
            header.Location = new Point(395, 24);
            header.Name = "header";
            header.Size = new Size(314, 46);
            header.TabIndex = 0;
            header.Text = "Student Dashboard";
            header.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(annbutton1);
            groupBox1.Controls.Add(fbtextbox1);
            groupBox1.Controls.Add(fbnlbl1);
            groupBox1.Location = new Point(647, 340);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(449, 206);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "FeedBack";
            // 
            // annbutton1
            // 
            annbutton1.Location = new Point(310, 159);
            annbutton1.Name = "annbutton1";
            annbutton1.Size = new Size(122, 41);
            annbutton1.TabIndex = 2;
            annbutton1.Text = "Post";
            annbutton1.UseVisualStyleBackColor = true;
            annbutton1.Click += annbutton1_Click;
            // 
            // fbtextbox1
            // 
            fbtextbox1.Location = new Point(9, 72);
            fbtextbox1.Name = "fbtextbox1";
            fbtextbox1.PlaceholderText = "Write FeedBack";
            fbtextbox1.Size = new Size(433, 31);
            fbtextbox1.TabIndex = 1;
            fbtextbox1.TextChanged += fbtextbox1_TextChanged;
            // 
            // fbnlbl1
            // 
            fbnlbl1.AutoSize = true;
            fbnlbl1.Location = new Point(139, 28);
            fbnlbl1.Name = "fbnlbl1";
            fbnlbl1.Size = new Size(86, 25);
            fbnlbl1.TabIndex = 0;
            fbnlbl1.Text = "FeedBack";
            // 
            // angroupbox1
            // 
            angroupbox1.Controls.Add(Announcments);
            angroupbox1.Location = new Point(71, 340);
            angroupbox1.Name = "angroupbox1";
            angroupbox1.Size = new Size(469, 206);
            angroupbox1.TabIndex = 5;
            angroupbox1.TabStop = false;
            angroupbox1.Text = "Announcements";
            // 
            // Announcments
            // 
            Announcments.FormattingEnabled = true;
            Announcments.Location = new Point(16, 60);
            Announcments.Name = "Announcments";
            Announcments.Size = new Size(433, 129);
            Announcments.TabIndex = 1;
            Announcments.SelectedIndexChanged += Feedbacks_SelectedIndexChanged;
            // 
            // groupBoxStu
            // 
            groupBoxStu.Controls.Add(unlbl);
            groupBoxStu.Controls.Add(usernameLbl);
            groupBoxStu.Controls.Add(albl1);
            groupBoxStu.Controls.Add(albl2);
            groupBoxStu.Controls.Add(albl3);
            groupBoxStu.Controls.Add(albl4);
            groupBoxStu.Controls.Add(albl5);
            groupBoxStu.Controls.Add(albl6);
            groupBoxStu.Controls.Add(lbl2);
            groupBoxStu.Controls.Add(lbl3);
            groupBoxStu.Controls.Add(lbl4);
            groupBoxStu.Controls.Add(lbl5);
            groupBoxStu.Controls.Add(lbl6);
            groupBoxStu.Controls.Add(lbl7);
            groupBoxStu.Location = new Point(71, 89);
            groupBoxStu.Name = "groupBoxStu";
            groupBoxStu.Size = new Size(645, 174);
            groupBoxStu.TabIndex = 6;
            groupBoxStu.TabStop = false;
            groupBoxStu.Text = "Stu";
            groupBoxStu.Enter += groupBoxStu_Enter;
            // 
            // unlbl
            // 
            unlbl.AutoSize = true;
            unlbl.Location = new Point(30, 134);
            unlbl.Name = "unlbl";
            unlbl.Size = new Size(42, 25);
            unlbl.TabIndex = 28;
            unlbl.Text = "(00)";
            unlbl.Click += unlbl_Click;
            // 
            // usernameLbl
            // 
            usernameLbl.Location = new Point(30, 100);
            usernameLbl.Name = "usernameLbl";
            usernameLbl.Size = new Size(96, 26);
            usernameLbl.TabIndex = 27;
            usernameLbl.Text = "UserName";
            // 
            // albl1
            // 
            albl1.AutoSize = true;
            albl1.Location = new Point(148, 133);
            albl1.Name = "albl1";
            albl1.Size = new Size(42, 25);
            albl1.TabIndex = 26;
            albl1.Text = "(00)";
            albl1.Click += albl1_Click;
            // 
            // albl2
            // 
            albl2.AutoSize = true;
            albl2.Location = new Point(249, 134);
            albl2.Name = "albl2";
            albl2.Size = new Size(42, 25);
            albl2.TabIndex = 25;
            albl2.Text = "(00)";
            albl2.Click += albl2_Click;
            // 
            // albl3
            // 
            albl3.AutoSize = true;
            albl3.Location = new Point(326, 134);
            albl3.Name = "albl3";
            albl3.Size = new Size(42, 25);
            albl3.TabIndex = 24;
            albl3.Text = "(00)";
            albl3.Click += albl3_Click;
            // 
            // albl4
            // 
            albl4.AutoSize = true;
            albl4.Location = new Point(414, 134);
            albl4.Name = "albl4";
            albl4.Size = new Size(42, 25);
            albl4.TabIndex = 23;
            albl4.Text = "(00)";
            albl4.Click += albl4_Click;
            // 
            // albl5
            // 
            albl5.AutoSize = true;
            albl5.Location = new Point(501, 134);
            albl5.Name = "albl5";
            albl5.Size = new Size(42, 25);
            albl5.TabIndex = 22;
            albl5.Text = "(00)";
            albl5.Click += albl5_Click;
            // 
            // albl6
            // 
            albl6.AutoSize = true;
            albl6.Location = new Point(577, 134);
            albl6.Name = "albl6";
            albl6.Size = new Size(42, 25);
            albl6.TabIndex = 21;
            albl6.Text = "(00)";
            albl6.Click += albl6_Click;
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.Location = new Point(148, 98);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(59, 25);
            lbl2.TabIndex = 20;
            lbl2.Text = "Name";
            // 
            // lbl3
            // 
            lbl3.AutoSize = true;
            lbl3.Location = new Point(249, 99);
            lbl3.Name = "lbl3";
            lbl3.Size = new Size(45, 25);
            lbl3.TabIndex = 19;
            lbl3.Text = "GPA";
            // 
            // lbl4
            // 
            lbl4.AutoSize = true;
            lbl4.Location = new Point(326, 99);
            lbl4.Name = "lbl4";
            lbl4.Size = new Size(70, 25);
            lbl4.TabIndex = 18;
            lbl4.Text = "Subject";
            // 
            // lbl5
            // 
            lbl5.AutoSize = true;
            lbl5.Location = new Point(414, 99);
            lbl5.Name = "lbl5";
            lbl5.Size = new Size(70, 25);
            lbl5.TabIndex = 17;
            lbl5.Text = "Subject";
            // 
            // lbl6
            // 
            lbl6.AutoSize = true;
            lbl6.Location = new Point(501, 99);
            lbl6.Name = "lbl6";
            lbl6.Size = new Size(70, 25);
            lbl6.TabIndex = 16;
            lbl6.Text = "Subject";
            // 
            // lbl7
            // 
            lbl7.Location = new Point(576, 99);
            lbl7.Name = "lbl7";
            lbl7.Size = new Size(59, 25);
            lbl7.TabIndex = 15;
            lbl7.Text = "Attend";
            // 
            // button1
            // 
            button1.Location = new Point(890, 108);
            button1.Name = "button1";
            button1.Size = new Size(119, 33);
            button1.TabIndex = 7;
            button1.Text = "Subject 1";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(890, 164);
            button2.Name = "button2";
            button2.Size = new Size(119, 33);
            button2.TabIndex = 8;
            button2.Text = "Subject 2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(890, 215);
            button3.Name = "button3";
            button3.Size = new Size(119, 33);
            button3.TabIndex = 9;
            button3.Text = "Subject 3";
            button3.UseVisualStyleBackColor = true;
            // 
            // unrlbl
            // 
            unrlbl.Location = new Point(871, 61);
            unrlbl.Name = "unrlbl";
            unrlbl.Size = new Size(157, 28);
            unrlbl.TabIndex = 10;
            unrlbl.Text = "Click To Unregister";
            // 
            // frmStudentdashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1118, 558);
            Controls.Add(unrlbl);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(groupBoxStu);
            Controls.Add(angroupbox1);
            Controls.Add(groupBox1);
            Controls.Add(header);
            Name = "frmStudentdashboard";
            Text = "frmStudentdashboard";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            angroupbox1.ResumeLayout(false);
            groupBoxStu.ResumeLayout(false);
            groupBoxStu.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label header;
        private GroupBox groupBox1;
        private Button annbutton1;
        private TextBox fbtextbox1;
        private Label fbnlbl1;
        private GroupBox angroupbox1;
        private ListBox Announcments;
        private GroupBox groupBoxStu;
        private Label unlbl;
        private Label usernameLbl;
        private Label albl1;
        private Label albl2;
        private Label albl3;
        private Label albl4;
        private Label albl5;
        private Label albl6;
        private Label lbl2;
        private Label lbl3;
        private Label lbl4;
        private Label lbl5;
        private Label lbl6;
        private Label lbl7;
        private Button button1;
        private Button button2;
        private Button button3;
        private Label unrlbl;
    }
}