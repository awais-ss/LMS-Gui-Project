namespace LMS_Gui
{
    partial class UserDashboard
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
            userOp1 = new Button();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            SuspendLayout();
            // 
            // userOp1
            // 
            userOp1.Location = new Point(223, 88);
            userOp1.Name = "userOp1";
            userOp1.Size = new Size(354, 50);
            userOp1.TabIndex = 0;
            userOp1.Text = "userOp1";
            userOp1.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(223, 200);
            button1.Name = "button1";
            button1.Size = new Size(354, 50);
            button1.TabIndex = 1;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(223, 256);
            button2.Name = "button2";
            button2.Size = new Size(354, 50);
            button2.TabIndex = 2;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(223, 144);
            button3.Name = "button3";
            button3.Size = new Size(354, 50);
            button3.TabIndex = 3;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(223, 312);
            button4.Name = "button4";
            button4.Size = new Size(354, 50);
            button4.TabIndex = 4;
            button4.Text = "button4";
            button4.UseVisualStyleBackColor = true;
            // 
            // UserDashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(userOp1);
            Name = "UserDashboard";
            Text = "UserDashboard";
            ResumeLayout(false);
        }

        #endregion

        private Button userOp1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
    }
}