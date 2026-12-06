namespace LMS_Gui
{
    partial class frmProfDashboard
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
            profdashlbl = new Label();
            psdataGridView = new DataGridView();
            psname = new DataGridViewTextBoxColumn();
            psgpa = new DataGridViewTextBoxColumn();
            pssub1 = new DataGridViewTextBoxColumn();
            pssub2 = new DataGridViewTextBoxColumn();
            pssub3 = new DataGridViewTextBoxColumn();
            psatt = new DataGridViewTextBoxColumn();
            groupBox = new GroupBox();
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
            btn1 = new Button();
            lbl1 = new Label();
            textBox1 = new TextBox();
            searchbyidlbl = new Label();
            fbgroupbox1 = new GroupBox();
            Feedbacks = new ListBox();
            groupBox2 = new GroupBox();
            annbutton1 = new Button();
            anntextbox1 = new TextBox();
            annlbl1 = new Label();
            ((System.ComponentModel.ISupportInitialize)psdataGridView).BeginInit();
            groupBox.SuspendLayout();
            fbgroupbox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // profdashlbl
            // 
            profdashlbl.Location = new Point(299, -1);
            profdashlbl.Name = "profdashlbl";
            profdashlbl.Size = new Size(411, 38);
            profdashlbl.TabIndex = 0;
            profdashlbl.Text = "Dashboard";
            profdashlbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // psdataGridView
            // 
            psdataGridView.AllowUserToAddRows = false;
            psdataGridView.AllowUserToDeleteRows = false;
            psdataGridView.ColumnHeadersHeight = 34;
            psdataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            psdataGridView.Columns.AddRange(new DataGridViewColumn[] { psname, psgpa, pssub1, pssub2, pssub3, psatt });
            psdataGridView.Location = new Point(12, 50);
            psdataGridView.Name = "psdataGridView";
            psdataGridView.RowHeadersVisible = false;
            psdataGridView.RowHeadersWidth = 62;
            psdataGridView.ScrollBars = ScrollBars.Vertical;
            psdataGridView.Size = new Size(444, 220);
            psdataGridView.TabIndex = 1;
            psdataGridView.CellContentClick += psdataGridView_CellContentClick;
            // 
            // psname
            // 
            psname.FillWeight = 75.7978745F;
            psname.HeaderText = "Name";
            psname.MinimumWidth = 8;
            psname.Name = "psname";
            psname.ReadOnly = true;
            psname.Width = 80;
            // 
            // psgpa
            // 
            psgpa.FillWeight = 68.54981F;
            psgpa.HeaderText = "GPA";
            psgpa.MinimumWidth = 8;
            psgpa.Name = "psgpa";
            psgpa.ReadOnly = true;
            psgpa.Width = 45;
            // 
            // pssub1
            // 
            pssub1.FillWeight = 109.4268F;
            pssub1.HeaderText = "Subject 1";
            pssub1.MinimumWidth = 8;
            pssub1.Name = "pssub1";
            pssub1.ReadOnly = true;
            pssub1.Width = 75;
            // 
            // pssub2
            // 
            pssub2.FillWeight = 109.874779F;
            pssub2.HeaderText = "Subject 2";
            pssub2.MinimumWidth = 8;
            pssub2.Name = "pssub2";
            pssub2.ReadOnly = true;
            pssub2.Width = 70;
            // 
            // pssub3
            // 
            pssub3.FillWeight = 110.250648F;
            pssub3.HeaderText = "Subject 3";
            pssub3.MinimumWidth = 8;
            pssub3.Name = "pssub3";
            pssub3.Width = 70;
            // 
            // psatt
            // 
            psatt.FillWeight = 126.100105F;
            psatt.HeaderText = "Attendence";
            psatt.MinimumWidth = 8;
            psatt.Name = "psatt";
            psatt.Width = 150;
            // 
            // groupBox
            // 
            groupBox.Controls.Add(albl1);
            groupBox.Controls.Add(albl2);
            groupBox.Controls.Add(albl3);
            groupBox.Controls.Add(albl4);
            groupBox.Controls.Add(albl5);
            groupBox.Controls.Add(albl6);
            groupBox.Controls.Add(lbl2);
            groupBox.Controls.Add(lbl3);
            groupBox.Controls.Add(lbl4);
            groupBox.Controls.Add(lbl5);
            groupBox.Controls.Add(lbl6);
            groupBox.Controls.Add(lbl7);
            groupBox.Controls.Add(btn1);
            groupBox.Controls.Add(lbl1);
            groupBox.Controls.Add(textBox1);
            groupBox.Location = new Point(553, 96);
            groupBox.Name = "groupBox";
            groupBox.Size = new Size(544, 149);
            groupBox.TabIndex = 2;
            groupBox.TabStop = false;
            groupBox.Text = "Student Detail";
            // 
            // albl1
            // 
            albl1.AutoSize = true;
            albl1.Location = new Point(20, 111);
            albl1.Name = "albl1";
            albl1.Size = new Size(42, 25);
            albl1.TabIndex = 14;
            albl1.Text = "(00)";
            albl1.Click += albl1_Click;
            // 
            // albl2
            // 
            albl2.AutoSize = true;
            albl2.Location = new Point(121, 112);
            albl2.Name = "albl2";
            albl2.Size = new Size(42, 25);
            albl2.TabIndex = 13;
            albl2.Text = "(00)";
            albl2.Click += albl2_Click;
            // 
            // albl3
            // 
            albl3.AutoSize = true;
            albl3.Location = new Point(198, 112);
            albl3.Name = "albl3";
            albl3.Size = new Size(42, 25);
            albl3.TabIndex = 12;
            albl3.Text = "(00)";
            albl3.Click += albl3_Click;
            // 
            // albl4
            // 
            albl4.AutoSize = true;
            albl4.Location = new Point(286, 112);
            albl4.Name = "albl4";
            albl4.Size = new Size(42, 25);
            albl4.TabIndex = 11;
            albl4.Text = "(00)";
            albl4.Click += albl4_Click;
            // 
            // albl5
            // 
            albl5.AutoSize = true;
            albl5.Location = new Point(373, 112);
            albl5.Name = "albl5";
            albl5.Size = new Size(42, 25);
            albl5.TabIndex = 10;
            albl5.Text = "(00)";
            albl5.Click += albl5_Click;
            // 
            // albl6
            // 
            albl6.AutoSize = true;
            albl6.Location = new Point(449, 112);
            albl6.Name = "albl6";
            albl6.Size = new Size(42, 25);
            albl6.TabIndex = 9;
            albl6.Text = "(00)";
            albl6.Click += albl6_Click;
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.Location = new Point(20, 76);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(59, 25);
            lbl2.TabIndex = 8;
            lbl2.Text = "Name";
            // 
            // lbl3
            // 
            lbl3.AutoSize = true;
            lbl3.Location = new Point(121, 77);
            lbl3.Name = "lbl3";
            lbl3.Size = new Size(45, 25);
            lbl3.TabIndex = 7;
            lbl3.Text = "GPA";
            // 
            // lbl4
            // 
            lbl4.AutoSize = true;
            lbl4.Location = new Point(198, 77);
            lbl4.Name = "lbl4";
            lbl4.Size = new Size(70, 25);
            lbl4.TabIndex = 6;
            lbl4.Text = "Subject";
            // 
            // lbl5
            // 
            lbl5.AutoSize = true;
            lbl5.Location = new Point(286, 77);
            lbl5.Name = "lbl5";
            lbl5.Size = new Size(70, 25);
            lbl5.TabIndex = 5;
            lbl5.Text = "Subject";
            // 
            // lbl6
            // 
            lbl6.AutoSize = true;
            lbl6.Location = new Point(373, 77);
            lbl6.Name = "lbl6";
            lbl6.Size = new Size(70, 25);
            lbl6.TabIndex = 4;
            lbl6.Text = "Subject";
            // 
            // lbl7
            // 
            lbl7.Location = new Point(448, 77);
            lbl7.Name = "lbl7";
            lbl7.Size = new Size(59, 25);
            lbl7.TabIndex = 3;
            lbl7.Text = "Attend";
            // 
            // btn1
            // 
            btn1.Location = new Point(415, 29);
            btn1.Name = "btn1";
            btn1.Size = new Size(103, 36);
            btn1.TabIndex = 2;
            btn1.Text = "Search";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btn1_Click;
            // 
            // lbl1
            // 
            lbl1.Location = new Point(20, 33);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(160, 27);
            lbl1.TabIndex = 1;
            lbl1.Text = "Enter Std By Name : ";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(239, 33);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(143, 31);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // searchbyidlbl
            // 
            searchbyidlbl.Location = new Point(553, 50);
            searchbyidlbl.Name = "searchbyidlbl";
            searchbyidlbl.Size = new Size(116, 38);
            searchbyidlbl.TabIndex = 0;
            searchbyidlbl.Text = "Search By Id";
            // 
            // fbgroupbox1
            // 
            fbgroupbox1.Controls.Add(Feedbacks);
            fbgroupbox1.Location = new Point(12, 326);
            fbgroupbox1.Name = "fbgroupbox1";
            fbgroupbox1.Size = new Size(449, 206);
            fbgroupbox1.TabIndex = 4;
            fbgroupbox1.TabStop = false;
            fbgroupbox1.Text = "Feedback";
            // 
            // Feedbacks
            // 
            Feedbacks.FormattingEnabled = true;
            Feedbacks.Location = new Point(9, 47);
            Feedbacks.Name = "Feedbacks";
            Feedbacks.Size = new Size(432, 154);
            Feedbacks.TabIndex = 1;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(annbutton1);
            groupBox2.Controls.Add(anntextbox1);
            groupBox2.Controls.Add(annlbl1);
            groupBox2.Location = new Point(564, 326);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(449, 206);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Announcement";
            // 
            // annbutton1
            // 
            annbutton1.Location = new Point(310, 159);
            annbutton1.Name = "annbutton1";
            annbutton1.Size = new Size(122, 41);
            annbutton1.TabIndex = 2;
            annbutton1.Text = "Post";
            annbutton1.UseVisualStyleBackColor = true;
            // 
            // anntextbox1
            // 
            anntextbox1.Location = new Point(9, 72);
            anntextbox1.Name = "anntextbox1";
            anntextbox1.PlaceholderText = "Write Announcemet";
            anntextbox1.Size = new Size(433, 31);
            anntextbox1.TabIndex = 1;
            // 
            // annlbl1
            // 
            annlbl1.AutoSize = true;
            annlbl1.Location = new Point(139, 28);
            annlbl1.Name = "annlbl1";
            annlbl1.Size = new Size(133, 25);
            annlbl1.TabIndex = 0;
            annlbl1.Text = "Announcement";
            // 
            // frmProfDashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1141, 724);
            Controls.Add(groupBox2);
            Controls.Add(fbgroupbox1);
            Controls.Add(searchbyidlbl);
            Controls.Add(groupBox);
            Controls.Add(psdataGridView);
            Controls.Add(profdashlbl);
            Name = "frmProfDashboard";
            Text = "e";
            ((System.ComponentModel.ISupportInitialize)psdataGridView).EndInit();
            groupBox.ResumeLayout(false);
            groupBox.PerformLayout();
            fbgroupbox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label profdashlbl;
        private DataGridView psdataGridView;
        private DataGridViewTextBoxColumn psname;
        private DataGridViewTextBoxColumn psgpa;
        private DataGridViewTextBoxColumn pssub1;
        private DataGridViewTextBoxColumn pssub2;
        private DataGridViewTextBoxColumn pssub3;
        private DataGridViewTextBoxColumn psatt;
        private GroupBox groupBox;
        private Label searchbyidlbl;
        private Label lbl2;
        private Label lbl3;
        private Label lbl4;
        private Label lbl5;
        private Label lbl6;
        private Label lbl7;
        private Button btn1;
        private Label lbl1;
        private TextBox textBox1;
        private Label albl1;
        private Label albl2;
        private Label albl3;
        private Label albl4;
        private Label albl5;
        private Label albl6;
        private GroupBox fbgroupbox1;
        private ListBox Feedbacks;
        private GroupBox groupBox2;
        private Button annbutton1;
        private TextBox anntextbox1;
        private Label annlbl1;
    }
}