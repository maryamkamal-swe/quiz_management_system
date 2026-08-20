namespace Quiz_System
{
    partial class StudentForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.LogoutButton = new Guna.UI2.WinForms.Guna2Button();
            this.ResultButton = new Guna.UI2.WinForms.Guna2Button();
            this.TestButton = new Guna.UI2.WinForms.Guna2Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.ButtonExit = new Guna.UI.WinForms.GunaButton();
            this.guna2Elipse2 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.uC_ViewResult1 = new Quiz_System.StudentR.UC_ViewResult();
            this.uC_taketest1 = new Quiz_System.Student.UC_taketest();
            this.panel1.SuspendLayout();
            this.guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.LogoutButton);
            this.panel1.Controls.Add(this.ResultButton);
            this.panel1.Controls.Add(this.TestButton);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.ButtonExit);
            this.panel1.Location = new System.Drawing.Point(12, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(306, 788);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Lucida Sans Unicode", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(106, 161);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 23);
            this.label1.TabIndex = 10;
            this.label1.Text = "STUDENT";
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.TargetControl = this;
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("guna2Panel1.BackgroundImage")));
            this.guna2Panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.guna2Panel1.Controls.Add(this.uC_ViewResult1);
            this.guna2Panel1.Controls.Add(this.uC_taketest1);
            this.guna2Panel1.Location = new System.Drawing.Point(299, -1);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(1091, 773);
            this.guna2Panel1.TabIndex = 1;
            // 
            // LogoutButton
            // 
            this.LogoutButton.BorderRadius = 18;
            this.LogoutButton.BorderThickness = 1;
            this.LogoutButton.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.LogoutButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.LogoutButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.LogoutButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.LogoutButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.LogoutButton.FillColor = System.Drawing.Color.Transparent;
            this.LogoutButton.Font = new System.Drawing.Font("Lucida Console", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LogoutButton.ForeColor = System.Drawing.Color.LightCoral;
            this.LogoutButton.HoverState.FillColor = System.Drawing.Color.LightCoral;
            this.LogoutButton.HoverState.ForeColor = System.Drawing.Color.White;
            this.LogoutButton.Image = ((System.Drawing.Image)(resources.GetObject("LogoutButton.Image")));
            this.LogoutButton.ImageSize = new System.Drawing.Size(30, 30);
            this.LogoutButton.Location = new System.Drawing.Point(66, 548);
            this.LogoutButton.Name = "LogoutButton";
            this.LogoutButton.Size = new System.Drawing.Size(156, 45);
            this.LogoutButton.TabIndex = 13;
            this.LogoutButton.Text = "LOGOUT";
            this.LogoutButton.Click += new System.EventHandler(this.LogoutButton_Click);
            // 
            // ResultButton
            // 
            this.ResultButton.BorderRadius = 18;
            this.ResultButton.BorderThickness = 1;
            this.ResultButton.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.ResultButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.ResultButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.ResultButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.ResultButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.ResultButton.FillColor = System.Drawing.Color.Transparent;
            this.ResultButton.Font = new System.Drawing.Font("Lucida Console", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ResultButton.ForeColor = System.Drawing.Color.LightCoral;
            this.ResultButton.HoverState.FillColor = System.Drawing.Color.LightCoral;
            this.ResultButton.HoverState.ForeColor = System.Drawing.Color.White;
            this.ResultButton.Image = ((System.Drawing.Image)(resources.GetObject("ResultButton.Image")));
            this.ResultButton.ImageSize = new System.Drawing.Size(30, 30);
            this.ResultButton.Location = new System.Drawing.Point(13, 404);
            this.ResultButton.Name = "ResultButton";
            this.ResultButton.Size = new System.Drawing.Size(269, 45);
            this.ResultButton.TabIndex = 12;
            this.ResultButton.Text = "View Result";
            this.ResultButton.Click += new System.EventHandler(this.ResultButton_Click);
            // 
            // TestButton
            // 
            this.TestButton.BorderRadius = 18;
            this.TestButton.BorderThickness = 1;
            this.TestButton.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.TestButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.TestButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.TestButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.TestButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.TestButton.FillColor = System.Drawing.Color.Transparent;
            this.TestButton.Font = new System.Drawing.Font("Lucida Console", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TestButton.ForeColor = System.Drawing.Color.LightCoral;
            this.TestButton.HoverState.FillColor = System.Drawing.Color.LightCoral;
            this.TestButton.HoverState.ForeColor = System.Drawing.Color.White;
            this.TestButton.Image = ((System.Drawing.Image)(resources.GetObject("TestButton.Image")));
            this.TestButton.ImageSize = new System.Drawing.Size(30, 30);
            this.TestButton.Location = new System.Drawing.Point(13, 294);
            this.TestButton.Name = "TestButton";
            this.TestButton.Size = new System.Drawing.Size(269, 45);
            this.TestButton.TabIndex = 11;
            this.TestButton.Text = "Take Test";
            this.TestButton.Click += new System.EventHandler(this.TestButton_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::Quiz_System.Properties.Resources.teacherwomanavatar_maestro_muje_2834;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(93, 42);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(129, 116);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // ButtonExit
            // 
            this.ButtonExit.AnimationHoverSpeed = 0.07F;
            this.ButtonExit.AnimationSpeed = 0.03F;
            this.ButtonExit.BackColor = System.Drawing.Color.White;
            this.ButtonExit.BaseColor = System.Drawing.Color.Transparent;
            this.ButtonExit.BorderColor = System.Drawing.Color.Black;
            this.ButtonExit.DialogResult = System.Windows.Forms.DialogResult.None;
            this.ButtonExit.FocusedColor = System.Drawing.Color.Empty;
            this.ButtonExit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ButtonExit.ForeColor = System.Drawing.Color.Transparent;
            this.ButtonExit.Image = global::Quiz_System.Properties.Resources.icons8_close_48;
            this.ButtonExit.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.ButtonExit.ImageSize = new System.Drawing.Size(60, 60);
            this.ButtonExit.Location = new System.Drawing.Point(10, 10);
            this.ButtonExit.Name = "ButtonExit";
            this.ButtonExit.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.ButtonExit.OnHoverBorderColor = System.Drawing.Color.Black;
            this.ButtonExit.OnHoverForeColor = System.Drawing.Color.White;
            this.ButtonExit.OnHoverImage = null;
            this.ButtonExit.OnPressedColor = System.Drawing.Color.Black;
            this.ButtonExit.Size = new System.Drawing.Size(77, 62);
            this.ButtonExit.TabIndex = 8;
            this.ButtonExit.Click += new System.EventHandler(this.ButtonExit_Click);
            // 
            // guna2Elipse2
            // 
            this.guna2Elipse2.TargetControl = this;
            // 
            // uC_ViewResult1
            // 
            this.uC_ViewResult1.BackColor = System.Drawing.Color.Snow;
            this.uC_ViewResult1.Location = new System.Drawing.Point(4, 3);
            this.uC_ViewResult1.Name = "uC_ViewResult1";
            this.uC_ViewResult1.Size = new System.Drawing.Size(1087, 815);
            this.uC_ViewResult1.TabIndex = 1;
            // 
            // uC_taketest1
            // 
            this.uC_taketest1.BackColor = System.Drawing.Color.Snow;
            this.uC_taketest1.Location = new System.Drawing.Point(0, 0);
            this.uC_taketest1.Name = "uC_taketest1";
            this.uC_taketest1.Size = new System.Drawing.Size(1087, 815);
            this.uC_taketest1.stdid = 0;
            this.uC_taketest1.StudentUsername = null;
            this.uC_taketest1.TabIndex = 0;
            this.uC_taketest1.Load += new System.EventHandler(this.uC_taketest1_Load);
            // 
            // StudentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1388, 784);
            this.Controls.Add(this.guna2Panel1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "StudentForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Student";
            this.Load += new System.EventHandler(this.StudentForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.guna2Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI.WinForms.GunaButton ButtonExit;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2Button TestButton;
        private Guna.UI2.WinForms.Guna2Button ResultButton;
        private Guna.UI2.WinForms.Guna2Button LogoutButton;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Student.UC_taketest uC_taketest1;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse2;
        private StudentR.UC_ViewResult uC_ViewResult1;
    }
}