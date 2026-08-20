using Quiz_System.Student;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quiz_System
{
    public partial class Form1 : Form
    {
        SQL obj = new SQL();
        string query;
    
        public Form1()
        {
            InitializeComponent();
        }

        private void ButtonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            teacherpanel.Visible = false;
            studentpanel.Visible = false;
            wronglabel.Visible= false;
            wronglabel2.Visible= false;
        }

        private void ComboBoxRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(ComboBoxRole.SelectedIndex == 0)
            {
                teacherpanel.Visible = true;
                studentpanel.Visible = false;
            }
            else if(ComboBoxRole.SelectedIndex == 1)
            {
                teacherpanel.Visible=false;
                studentpanel.Visible=true;
            }
        }

        private void showcheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (showcheckBox.Checked == true)
            {
                Password.PasswordChar = '\0';
                showcheckBox.Text = "Hide Password";
            }
            else 
            {
                Password.PasswordChar = '*';
                showcheckBox.Text = "Show Password";
            }
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            string enteredUsername = NameTextBox.Text.Trim();
            string enteredPassword = Password.Text.Trim();

            // Corrected query string
            query = $"SELECT username FROM teacher WHERE username = '{enteredUsername}' AND password = '{enteredPassword}'";

            DataSet result = obj.getData(query);

            if (result.Tables.Count <= 0 || result.Tables[0].Rows.Count <= 0)
            {
                wronglabel.Visible = true;
               
            }
            else
            {

                wronglabel.Visible = false;
                TeacherForm teacherForm = new TeacherForm();
                teacherForm.Show();
                this.Hide();

            }
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                PasswordTextBox.PasswordChar = '\0';
                checkBox1.Text = "Hide Password";
            }
            else
            {
                PasswordTextBox.PasswordChar = '*';
                checkBox1.Text = "Show Password";
            }
        }
        private void StdButton_Click(object sender, EventArgs e)
        {
            string enteredUsername =stdnameText.Text.Trim();
            string enteredPassword = PasswordTextBox.Text.Trim();

          
            query = $"SELECT username,rollno FROM student WHERE username = '{enteredUsername}' AND password = '{enteredPassword}'";

            DataSet result = obj.getData(query);

            if (result.Tables.Count <= 0 || result.Tables[0].Rows.Count <= 0)
            {
                wronglabel2.Visible = true;
            }
            else
            {
                wronglabel2.Visible = false;
                StudentForm std = new StudentForm();
                int rollno = Convert.ToInt32(result.Tables[0].Rows[0]["rollno"]);
                std.st_id = rollno;
                std.Stdusername = enteredUsername;
                std.Show();
                this.Hide();
                

            }
        }


        private void gunaButton2_Click(object sender, EventArgs e)
        {
            Register reg = new Register();
            reg.Show();
            this.Hide();
        }

       
    }
}
    
