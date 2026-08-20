namespace Quiz_System
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.teacherpanel = new System.Windows.Forms.Panel();
            this.showcheckBox = new System.Windows.Forms.CheckBox();
            this.LoginButton = new Guna.UI.WinForms.GunaButton();
            this.Password = new Guna.UI.WinForms.GunaTextBox();
            this.NameTextBox = new Guna.UI.WinForms.GunaTextBox();
            this.wronglabel = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.ComboBoxRole = new Guna.UI.WinForms.GunaComboBox();
            this.ButtonExit = new Guna.UI.WinForms.GunaButton();
            this.studentpanel = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.PasswordTextBox = new Guna.UI.WinForms.GunaTextBox();
            this.gunaButton2 = new Guna.UI.WinForms.GunaButton();
            this.StdButton = new Guna.UI.WinForms.GunaButton();
            this.stdnameText = new Guna.UI.WinForms.GunaTextBox();
            this.wronglabel2 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.teacherpanel.SuspendLayout();
            this.studentpanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Lucida Bright", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(476, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(504, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "Online Quiz/Exam System";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Lucida Fax", 18F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label2.Location = new System.Drawing.Point(586, 145);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(224, 28);
            this.label2.TabIndex = 1;
            this.label2.Text = "Choose your role";
            // 
            // teacherpanel
            // 
            this.teacherpanel.Controls.Add(this.studentpanel);
            this.teacherpanel.Controls.Add(this.showcheckBox);
            this.teacherpanel.Controls.Add(this.LoginButton);
            this.teacherpanel.Controls.Add(this.Password);
            this.teacherpanel.Controls.Add(this.NameTextBox);
            this.teacherpanel.Controls.Add(this.wronglabel);
            this.teacherpanel.Controls.Add(this.label5);
            this.teacherpanel.Controls.Add(this.label4);
            this.teacherpanel.Controls.Add(this.label3);
            this.teacherpanel.Location = new System.Drawing.Point(513, 276);
            this.teacherpanel.Name = "teacherpanel";
            this.teacherpanel.Size = new System.Drawing.Size(380, 501);
            this.teacherpanel.TabIndex = 4;
            // 
            // showcheckBox
            // 
            this.showcheckBox.AutoSize = true;
            this.showcheckBox.Font = new System.Drawing.Font("Lucida Fax", 11.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.showcheckBox.Location = new System.Drawing.Point(119, 302);
            this.showcheckBox.Name = "showcheckBox";
            this.showcheckBox.Size = new System.Drawing.Size(138, 21);
            this.showcheckBox.TabIndex = 9;
            this.showcheckBox.Text = "Show Password";
            this.showcheckBox.UseVisualStyleBackColor = true;
            this.showcheckBox.CheckedChanged += new System.EventHandler(this.showcheckBox_CheckedChanged);
            // 
            // LoginButton
            // 
            this.LoginButton.AnimationHoverSpeed = 0.07F;
            this.LoginButton.AnimationSpeed = 0.03F;
            this.LoginButton.BackColor = System.Drawing.Color.Transparent;
            this.LoginButton.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.LoginButton.BorderColor = System.Drawing.Color.Black;
            this.LoginButton.BorderSize = 1;
            this.LoginButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.LoginButton.FocusedColor = System.Drawing.Color.Empty;
            this.LoginButton.Font = new System.Drawing.Font("Lucida Console", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LoginButton.ForeColor = System.Drawing.Color.White;
            this.LoginButton.Image = null;
            this.LoginButton.ImageSize = new System.Drawing.Size(20, 20);
            this.LoginButton.Location = new System.Drawing.Point(19, 360);
            this.LoginButton.Name = "LoginButton";
            this.LoginButton.OnHoverBaseColor = System.Drawing.Color.White;
            this.LoginButton.OnHoverBorderColor = System.Drawing.Color.Black;
            this.LoginButton.OnHoverForeColor = System.Drawing.Color.LightCoral;
            this.LoginButton.OnHoverImage = null;
            this.LoginButton.OnPressedColor = System.Drawing.Color.Black;
            this.LoginButton.Radius = 20;
            this.LoginButton.Size = new System.Drawing.Size(341, 42);
            this.LoginButton.TabIndex = 8;
            this.LoginButton.Text = "LOGIN";
            this.LoginButton.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.LoginButton.Click += new System.EventHandler(this.LoginButton_Click);
            // 
            // Password
            // 
            this.Password.BaseColor = System.Drawing.Color.White;
            this.Password.BorderColor = System.Drawing.Color.Silver;
            this.Password.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Password.FocusedBaseColor = System.Drawing.Color.White;
            this.Password.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.Password.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.Password.Font = new System.Drawing.Font("Lucida Fax", 12F);
            this.Password.Location = new System.Drawing.Point(19, 247);
            this.Password.Name = "Password";
            this.Password.PasswordChar = '*';
            this.Password.SelectedText = "";
            this.Password.Size = new System.Drawing.Size(341, 36);
            this.Password.TabIndex = 7;
            this.Password.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // NameTextBox
            // 
            this.NameTextBox.BaseColor = System.Drawing.Color.White;
            this.NameTextBox.BorderColor = System.Drawing.Color.Silver;
            this.NameTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.NameTextBox.FocusedBaseColor = System.Drawing.Color.White;
            this.NameTextBox.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.NameTextBox.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.NameTextBox.Font = new System.Drawing.Font("Lucida Fax", 12F);
            this.NameTextBox.Location = new System.Drawing.Point(19, 146);
            this.NameTextBox.Name = "NameTextBox";
            this.NameTextBox.PasswordChar = '\0';
            this.NameTextBox.SelectedText = "";
            this.NameTextBox.Size = new System.Drawing.Size(341, 36);
            this.NameTextBox.TabIndex = 6;
            this.NameTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // wronglabel
            // 
            this.wronglabel.AutoSize = true;
            this.wronglabel.BackColor = System.Drawing.Color.Transparent;
            this.wronglabel.Font = new System.Drawing.Font("Lucida Bright", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.wronglabel.ForeColor = System.Drawing.Color.Firebrick;
            this.wronglabel.Location = new System.Drawing.Point(123, 445);
            this.wronglabel.Name = "wronglabel";
            this.wronglabel.Size = new System.Drawing.Size(154, 18);
            this.wronglabel.TabIndex = 3;
            this.wronglabel.Text = "Incorrect Credentials";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Lucida Console", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(109, 213);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(148, 17);
            this.label5.TabIndex = 2;
            this.label5.Text = "Enter Password";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Lucida Console", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(109, 115);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(148, 17);
            this.label4.TabIndex = 1;
            this.label4.Text = "Enter Username";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Lucida Fax", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(78, 36);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(218, 32);
            this.label3.TabIndex = 0;
            this.label3.Text = "Teacher Login";
            // 
            // ComboBoxRole
            // 
            this.ComboBoxRole.BackColor = System.Drawing.Color.Transparent;
            this.ComboBoxRole.BaseColor = System.Drawing.Color.White;
            this.ComboBoxRole.BorderColor = System.Drawing.Color.Silver;
            this.ComboBoxRole.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.ComboBoxRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ComboBoxRole.FocusedColor = System.Drawing.Color.Empty;
            this.ComboBoxRole.Font = new System.Drawing.Font("Lucida Sans Unicode", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ComboBoxRole.ForeColor = System.Drawing.Color.Black;
            this.ComboBoxRole.FormattingEnabled = true;
            this.ComboBoxRole.Items.AddRange(new object[] {
            "Teacher",
            "Student"});
            this.ComboBoxRole.Location = new System.Drawing.Point(510, 185);
            this.ComboBoxRole.Name = "ComboBoxRole";
            this.ComboBoxRole.OnHoverItemBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ComboBoxRole.OnHoverItemForeColor = System.Drawing.Color.White;
            this.ComboBoxRole.Size = new System.Drawing.Size(391, 33);
            this.ComboBoxRole.TabIndex = 5;
            this.ComboBoxRole.SelectedIndexChanged += new System.EventHandler(this.ComboBoxRole_SelectedIndexChanged);
            // 
            // ButtonExit
            // 
            this.ButtonExit.AnimationHoverSpeed = 0.07F;
            this.ButtonExit.AnimationSpeed = 0.03F;
            this.ButtonExit.BackColor = System.Drawing.Color.Transparent;
            this.ButtonExit.BaseColor = System.Drawing.Color.Transparent;
            this.ButtonExit.BorderColor = System.Drawing.Color.Black;
            this.ButtonExit.DialogResult = System.Windows.Forms.DialogResult.None;
            this.ButtonExit.FocusedColor = System.Drawing.Color.Empty;
            this.ButtonExit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ButtonExit.ForeColor = System.Drawing.Color.Transparent;
            this.ButtonExit.Image = global::Quiz_System.Properties.Resources.icons8_close_48;
            this.ButtonExit.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.ButtonExit.ImageSize = new System.Drawing.Size(60, 60);
            this.ButtonExit.Location = new System.Drawing.Point(1253, 42);
            this.ButtonExit.Name = "ButtonExit";
            this.ButtonExit.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.ButtonExit.OnHoverBorderColor = System.Drawing.Color.Black;
            this.ButtonExit.OnHoverForeColor = System.Drawing.Color.White;
            this.ButtonExit.OnHoverImage = null;
            this.ButtonExit.OnPressedColor = System.Drawing.Color.Black;
            this.ButtonExit.Size = new System.Drawing.Size(77, 62);
            this.ButtonExit.TabIndex = 6;
            this.ButtonExit.Click += new System.EventHandler(this.ButtonExit_Click);
            // 
            // studentpanel
            // 
            this.studentpanel.Controls.Add(this.checkBox1);
            this.studentpanel.Controls.Add(this.label6);
            this.studentpanel.Controls.Add(this.PasswordTextBox);
            this.studentpanel.Controls.Add(this.gunaButton2);
            this.studentpanel.Controls.Add(this.StdButton);
            this.studentpanel.Controls.Add(this.stdnameText);
            this.studentpanel.Controls.Add(this.wronglabel2);
            this.studentpanel.Controls.Add(this.label8);
            this.studentpanel.Controls.Add(this.label9);
            this.studentpanel.Location = new System.Drawing.Point(1, 1);
            this.studentpanel.Name = "studentpanel";
            this.studentpanel.Size = new System.Drawing.Size(380, 501);
            this.studentpanel.TabIndex = 7;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Lucida Console", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(109, 213);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(148, 17);
            this.label6.TabIndex = 11;
            this.label6.Text = "Enter Password";
            // 
            // PasswordTextBox
            // 
            this.PasswordTextBox.BaseColor = System.Drawing.Color.White;
            this.PasswordTextBox.BorderColor = System.Drawing.Color.Silver;
            this.PasswordTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.PasswordTextBox.FocusedBaseColor = System.Drawing.Color.White;
            this.PasswordTextBox.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.PasswordTextBox.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.PasswordTextBox.Font = new System.Drawing.Font("Lucida Fax", 12F);
            this.PasswordTextBox.Location = new System.Drawing.Point(19, 247);
            this.PasswordTextBox.Name = "PasswordTextBox";
            this.PasswordTextBox.PasswordChar = '*';
            this.PasswordTextBox.SelectedText = "";
            this.PasswordTextBox.Size = new System.Drawing.Size(341, 36);
            this.PasswordTextBox.TabIndex = 10;
            this.PasswordTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // gunaButton2
            // 
            this.gunaButton2.AnimationHoverSpeed = 0.07F;
            this.gunaButton2.AnimationSpeed = 0.03F;
            this.gunaButton2.BackColor = System.Drawing.Color.Transparent;
            this.gunaButton2.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.gunaButton2.BorderColor = System.Drawing.Color.Black;
            this.gunaButton2.BorderSize = 1;
            this.gunaButton2.DialogResult = System.Windows.Forms.DialogResult.None;
            this.gunaButton2.FocusedColor = System.Drawing.Color.Empty;
            this.gunaButton2.Font = new System.Drawing.Font("Lucida Console", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaButton2.ForeColor = System.Drawing.Color.White;
            this.gunaButton2.Image = null;
            this.gunaButton2.ImageSize = new System.Drawing.Size(20, 20);
            this.gunaButton2.Location = new System.Drawing.Point(19, 400);
            this.gunaButton2.Name = "gunaButton2";
            this.gunaButton2.OnHoverBaseColor = System.Drawing.Color.White;
            this.gunaButton2.OnHoverBorderColor = System.Drawing.Color.Black;
            this.gunaButton2.OnHoverForeColor = System.Drawing.Color.LightCoral;
            this.gunaButton2.OnHoverImage = null;
            this.gunaButton2.OnPressedColor = System.Drawing.Color.Black;
            this.gunaButton2.Radius = 20;
            this.gunaButton2.Size = new System.Drawing.Size(341, 42);
            this.gunaButton2.TabIndex = 9;
            this.gunaButton2.Text = "REGISTER";
            this.gunaButton2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.gunaButton2.Click += new System.EventHandler(this.gunaButton2_Click);
            // 
            // StdButton
            // 
            this.StdButton.AnimationHoverSpeed = 0.07F;
            this.StdButton.AnimationSpeed = 0.03F;
            this.StdButton.BackColor = System.Drawing.Color.Transparent;
            this.StdButton.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.StdButton.BorderColor = System.Drawing.Color.Black;
            this.StdButton.BorderSize = 1;
            this.StdButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.StdButton.FocusedColor = System.Drawing.Color.Empty;
            this.StdButton.Font = new System.Drawing.Font("Lucida Console", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StdButton.ForeColor = System.Drawing.Color.White;
            this.StdButton.Image = null;
            this.StdButton.ImageSize = new System.Drawing.Size(20, 20);
            this.StdButton.Location = new System.Drawing.Point(19, 335);
            this.StdButton.Name = "StdButton";
            this.StdButton.OnHoverBaseColor = System.Drawing.Color.White;
            this.StdButton.OnHoverBorderColor = System.Drawing.Color.Black;
            this.StdButton.OnHoverForeColor = System.Drawing.Color.LightCoral;
            this.StdButton.OnHoverImage = null;
            this.StdButton.OnPressedColor = System.Drawing.Color.Black;
            this.StdButton.Radius = 20;
            this.StdButton.Size = new System.Drawing.Size(341, 42);
            this.StdButton.TabIndex = 8;
            this.StdButton.Text = "LOGIN";
            this.StdButton.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.StdButton.Click += new System.EventHandler(this.StdButton_Click);
            // 
            // stdnameText
            // 
            this.stdnameText.BaseColor = System.Drawing.Color.White;
            this.stdnameText.BorderColor = System.Drawing.Color.Silver;
            this.stdnameText.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.stdnameText.FocusedBaseColor = System.Drawing.Color.White;
            this.stdnameText.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.stdnameText.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.stdnameText.Font = new System.Drawing.Font("Lucida Fax", 12F);
            this.stdnameText.Location = new System.Drawing.Point(19, 146);
            this.stdnameText.Name = "stdnameText";
            this.stdnameText.PasswordChar = '\0';
            this.stdnameText.SelectedText = "";
            this.stdnameText.Size = new System.Drawing.Size(341, 36);
            this.stdnameText.TabIndex = 6;
            this.stdnameText.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // wronglabel2
            // 
            this.wronglabel2.AutoSize = true;
            this.wronglabel2.BackColor = System.Drawing.Color.Transparent;
            this.wronglabel2.Font = new System.Drawing.Font("Lucida Bright", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.wronglabel2.ForeColor = System.Drawing.Color.Firebrick;
            this.wronglabel2.Location = new System.Drawing.Point(110, 460);
            this.wronglabel2.Name = "wronglabel2";
            this.wronglabel2.Size = new System.Drawing.Size(154, 18);
            this.wronglabel2.TabIndex = 3;
            this.wronglabel2.Text = "Incorrect Credentials";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Lucida Console", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(109, 115);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(148, 17);
            this.label8.TabIndex = 1;
            this.label8.Text = "Enter Username";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Lucida Fax", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(78, 36);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(215, 32);
            this.label9.TabIndex = 0;
            this.label9.Text = "Student Login";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Font = new System.Drawing.Font("Lucida Fax", 11.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox1.Location = new System.Drawing.Point(126, 289);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(138, 21);
            this.checkBox1.TabIndex = 12;
            this.checkBox1.Text = "Show Password";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::Quiz_System.Properties.Resources.jess_bailey_l3N9Q27zULw_unsplash;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1404, 823);
            this.Controls.Add(this.ButtonExit);
            this.Controls.Add(this.ComboBoxRole);
            this.Controls.Add(this.teacherpanel);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.teacherpanel.ResumeLayout(false);
            this.teacherpanel.PerformLayout();
            this.studentpanel.ResumeLayout(false);
            this.studentpanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel teacherpanel;
        private System.Windows.Forms.Label wronglabel;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private Guna.UI.WinForms.GunaComboBox ComboBoxRole;
        private Guna.UI.WinForms.GunaButton ButtonExit;
        private Guna.UI.WinForms.GunaTextBox NameTextBox;
        private Guna.UI.WinForms.GunaButton LoginButton;
        private Guna.UI.WinForms.GunaTextBox Password;
        private System.Windows.Forms.CheckBox showcheckBox;
        private System.Windows.Forms.Panel studentpanel;
        private Guna.UI.WinForms.GunaButton StdButton;
        private Guna.UI.WinForms.GunaTextBox stdnameText;
        private System.Windows.Forms.Label wronglabel2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private Guna.UI.WinForms.GunaButton gunaButton2;
        private System.Windows.Forms.Label label6;
        private Guna.UI.WinForms.GunaTextBox PasswordTextBox;
        private System.Windows.Forms.CheckBox checkBox1;
    }
}

