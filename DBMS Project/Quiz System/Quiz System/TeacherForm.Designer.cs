namespace Quiz_System
{
    partial class TeacherForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TeacherForm));
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.guna2Elipse2 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.guna2Elipse3 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.ButtonExit = new Guna.UI.WinForms.GunaButton();
            this.LogoutButton = new Guna.UI2.WinForms.Guna2Button();
            this.ResultButton = new Guna.UI2.WinForms.Guna2Button();
            this.DelButton = new Guna.UI2.WinForms.Guna2Button();
            this.EditButton = new Guna.UI2.WinForms.Guna2Button();
            this.AddButton = new Guna.UI2.WinForms.Guna2Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.guna2Elipse4 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.uC_Result1 = new Quiz_System.TeacherUc.UC_Result();
            this.uC_Delete1 = new Quiz_System.TeacherUc.UC_Delete();
            this.uC_Update1 = new Quiz_System.TeacherUc.UC_Update();
            this.uC_AddQuestion1 = new Quiz_System.TeacherUc.UC_AddQuestion();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Lucida Sans Unicode", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(120, 139);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "TEACHER";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Snow;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.ButtonExit);
            this.panel1.Controls.Add(this.LogoutButton);
            this.panel1.Controls.Add(this.ResultButton);
            this.panel1.Controls.Add(this.DelButton);
            this.panel1.Controls.Add(this.EditButton);
            this.panel1.Controls.Add(this.AddButton);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Location = new System.Drawing.Point(3, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(306, 819);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.TargetControl = this.panel3;
            // 
            // guna2Elipse2
            // 
            this.guna2Elipse2.TargetControl = this;
            // 
            // guna2Elipse3
            // 
            this.guna2Elipse3.TargetControl = this;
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
            this.ButtonExit.Location = new System.Drawing.Point(3, 3);
            this.ButtonExit.Name = "ButtonExit";
            this.ButtonExit.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.ButtonExit.OnHoverBorderColor = System.Drawing.Color.Black;
            this.ButtonExit.OnHoverForeColor = System.Drawing.Color.White;
            this.ButtonExit.OnHoverImage = null;
            this.ButtonExit.OnPressedColor = System.Drawing.Color.Black;
            this.ButtonExit.Size = new System.Drawing.Size(77, 62);
            this.ButtonExit.TabIndex = 7;
            this.ButtonExit.Click += new System.EventHandler(this.ButtonExit_Click_1);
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
            this.LogoutButton.Location = new System.Drawing.Point(65, 511);
            this.LogoutButton.Name = "LogoutButton";
            this.LogoutButton.Size = new System.Drawing.Size(156, 45);
            this.LogoutButton.TabIndex = 6;
            this.LogoutButton.Text = "LOGOUT";
            this.LogoutButton.Click += new System.EventHandler(this.LogoutButton_Click_1);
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
            this.ResultButton.Location = new System.Drawing.Point(16, 435);
            this.ResultButton.Name = "ResultButton";
            this.ResultButton.Size = new System.Drawing.Size(269, 45);
            this.ResultButton.TabIndex = 5;
            this.ResultButton.Text = "Student\'s Result";
            this.ResultButton.Click += new System.EventHandler(this.ResultButton_Click_1);
            // 
            // DelButton
            // 
            this.DelButton.BorderRadius = 18;
            this.DelButton.BorderThickness = 1;
            this.DelButton.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.DelButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.DelButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.DelButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.DelButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.DelButton.FillColor = System.Drawing.Color.Transparent;
            this.DelButton.Font = new System.Drawing.Font("Lucida Console", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DelButton.ForeColor = System.Drawing.Color.LightCoral;
            this.DelButton.HoverState.FillColor = System.Drawing.Color.LightCoral;
            this.DelButton.HoverState.ForeColor = System.Drawing.Color.White;
            this.DelButton.Image = ((System.Drawing.Image)(resources.GetObject("DelButton.Image")));
            this.DelButton.ImageSize = new System.Drawing.Size(30, 30);
            this.DelButton.Location = new System.Drawing.Point(16, 361);
            this.DelButton.Name = "DelButton";
            this.DelButton.Size = new System.Drawing.Size(269, 45);
            this.DelButton.TabIndex = 4;
            this.DelButton.Text = "Delete Question";
            this.DelButton.Click += new System.EventHandler(this.DelButton_Click);
            // 
            // EditButton
            // 
            this.EditButton.BorderRadius = 18;
            this.EditButton.BorderThickness = 1;
            this.EditButton.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.EditButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.EditButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.EditButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.EditButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.EditButton.FillColor = System.Drawing.Color.Transparent;
            this.EditButton.Font = new System.Drawing.Font("Lucida Console", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EditButton.ForeColor = System.Drawing.Color.LightCoral;
            this.EditButton.HoverState.FillColor = System.Drawing.Color.LightCoral;
            this.EditButton.HoverState.ForeColor = System.Drawing.Color.White;
            this.EditButton.Image = ((System.Drawing.Image)(resources.GetObject("EditButton.Image")));
            this.EditButton.ImageSize = new System.Drawing.Size(30, 30);
            this.EditButton.Location = new System.Drawing.Point(16, 288);
            this.EditButton.Name = "EditButton";
            this.EditButton.Size = new System.Drawing.Size(269, 45);
            this.EditButton.TabIndex = 3;
            this.EditButton.Text = "Edit Question";
            this.EditButton.Click += new System.EventHandler(this.EditButton_Click_1);
            // 
            // AddButton
            // 
            this.AddButton.BorderRadius = 18;
            this.AddButton.BorderThickness = 1;
            this.AddButton.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.AddButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.AddButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.AddButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.AddButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.AddButton.FillColor = System.Drawing.Color.Transparent;
            this.AddButton.Font = new System.Drawing.Font("Lucida Console", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddButton.ForeColor = System.Drawing.Color.LightCoral;
            this.AddButton.HoverState.FillColor = System.Drawing.Color.LightCoral;
            this.AddButton.HoverState.ForeColor = System.Drawing.Color.White;
            this.AddButton.Image = ((System.Drawing.Image)(resources.GetObject("AddButton.Image")));
            this.AddButton.ImageSize = new System.Drawing.Size(30, 30);
            this.AddButton.Location = new System.Drawing.Point(16, 211);
            this.AddButton.Name = "AddButton";
            this.AddButton.Size = new System.Drawing.Size(269, 45);
            this.AddButton.TabIndex = 2;
            this.AddButton.Text = "Add New Question";
            this.AddButton.Click += new System.EventHandler(this.AddButton_Click_1);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::Quiz_System.Properties.Resources.teacherwomanavatar_maestro_muje_2834;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(110, 20);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(129, 116);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Transparent;
            this.panel3.BackgroundImage = global::Quiz_System.Properties.Resources.pexels_karolina_grabowska_69523941;
            this.panel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel3.Controls.Add(this.uC_Result1);
            this.panel3.Controls.Add(this.uC_Delete1);
            this.panel3.Controls.Add(this.uC_Update1);
            this.panel3.Controls.Add(this.uC_AddQuestion1);
            this.panel3.Location = new System.Drawing.Point(312, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1090, 819);
            this.panel3.TabIndex = 0;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // guna2Elipse4
            // 
            this.guna2Elipse4.TargetControl = this;
            // 
            // uC_Result1
            // 
            this.uC_Result1.BackColor = System.Drawing.Color.Snow;
            this.uC_Result1.Location = new System.Drawing.Point(0, 1);
            this.uC_Result1.Name = "uC_Result1";
            this.uC_Result1.Size = new System.Drawing.Size(1087, 815);
            this.uC_Result1.TabIndex = 3;
            // 
            // uC_Delete1
            // 
            this.uC_Delete1.BackColor = System.Drawing.Color.Snow;
            this.uC_Delete1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.uC_Delete1.Location = new System.Drawing.Point(0, 1);
            this.uC_Delete1.Name = "uC_Delete1";
            this.uC_Delete1.Size = new System.Drawing.Size(1087, 815);
            this.uC_Delete1.TabIndex = 2;
            // 
            // uC_Update1
            // 
            this.uC_Update1.BackColor = System.Drawing.Color.Snow;
            this.uC_Update1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.uC_Update1.Location = new System.Drawing.Point(-4, 0);
            this.uC_Update1.Name = "uC_Update1";
            this.uC_Update1.Size = new System.Drawing.Size(1091, 819);
            this.uC_Update1.TabIndex = 1;
            // 
            // uC_AddQuestion1
            // 
            this.uC_AddQuestion1.BackColor = System.Drawing.Color.Snow;
            this.uC_AddQuestion1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.uC_AddQuestion1.Location = new System.Drawing.Point(0, 0);
            this.uC_AddQuestion1.Name = "uC_AddQuestion1";
            this.uC_AddQuestion1.Size = new System.Drawing.Size(1095, 819);
            this.uC_AddQuestion1.TabIndex = 0;
            // 
            // TeacherForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1404, 823);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel3);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "TeacherForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TeacherForm";
            this.Load += new System.EventHandler(this.TeacherForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2Button AddButton;
        private Guna.UI2.WinForms.Guna2Button LogoutButton;
        private Guna.UI2.WinForms.Guna2Button ResultButton;
        private Guna.UI2.WinForms.Guna2Button DelButton;
        private Guna.UI2.WinForms.Guna2Button EditButton;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private TeacherUc.UC_AddQuestion uC_AddQuestion1;
        private Guna.UI.WinForms.GunaButton ButtonExit;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse2;
        private TeacherUc.UC_Update uC_Update1;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse3;
        private TeacherUc.UC_Delete uC_Delete1;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse4;
        private TeacherUc.UC_Result uC_Result1;
    }
}