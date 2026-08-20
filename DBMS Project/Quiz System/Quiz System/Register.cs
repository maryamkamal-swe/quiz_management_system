using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Quiz_System
{
    public partial class Register : Form
    {
        SQL obj = new SQL();
        public int age;
       public string g;
        public Register()
        {
            InitializeComponent();
        }

        private void Register_Load(object sender, EventArgs e)
        {

        }

        private void regButton2_Click(object sender, EventArgs e)
        {
            string enteredUsername = usernameTextBox5.Text.Trim();
            string enteredPassword =passTextBox6.Text.Trim();
            string confirmedPassword = passconfirm.Text.Trim();

           
            if (string.IsNullOrEmpty(enteredUsername) || string.IsNullOrEmpty(enteredPassword) || 
     string.IsNullOrEmpty(nameTextBox.Text) || 
     string.IsNullOrEmpty(contactTextBox4.Text) || string.IsNullOrEmpty(emailTextBox2.Text) ||
     string.IsNullOrEmpty(addTextBox3.Text) )
    
            {
                MessageBox.Show("Please enter all required information.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (UserExists(enteredUsername, enteredPassword))
            {
                MessageBox.Show("User already exists. Please choose a different username or login.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (enteredPassword != confirmedPassword)
            {
                errorProvider1.SetError(passconfirm, "Passwords do not match");
                return;
            }
            else
            {
                errorProvider1.SetError(passconfirm, "");
            }

            DateTime selectedDate = DateTimePicker1.Value;

            if (guna2RadioButton1.Checked)
            {
                
            }
            else if (guna2RadioButton2.Checked)
            {
               
            }
           
            else
            {
                MessageBox.Show("Please enter all required information.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            age = CalculateAge(selectedDate, DateTime.Now);
            if (age == 0)
            {
                MessageBox.Show("Select an appropiate dob", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            RegisterUser(enteredUsername, enteredPassword);
        }

        private bool UserExists(string username, string password)
        {
            string query = "SELECT 1 FROM student WHERE username = '"+username+"' AND password = '"+password+"'";
            

            return obj.Exists(query);
        }

        private void RegisterUser(string username, string password)
        {

         
            if (guna2RadioButton2.Checked)
            {
                g = "Male";
            }
            else if (guna2RadioButton2.Checked)
            {
                g = "Female";
            }
            agelabel.Text = age.ToString();
            string insertQuery = "INSERT INTO student (Name,Gender,age,Contact_No,Email,Address,username, password) VALUES ('"+nameTextBox.Text+"','"+g+"','"+age+"','"+contactTextBox4.Text +"','"+emailTextBox2.Text+"','"+addTextBox3.Text +"','"+username+"','"+password+"')";

            obj.setData(insertQuery, "New student data inserted");
           
            if (MessageBox.Show("Registration successful!, Want to login?", "Success", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                this.Hide();
                Form1 f1 = new Form1();
                f1.Show();
            }
            else
            {
                Application.Exit();
            }
            
            
        }
        private int CalculateAge(DateTime birthDate, DateTime currentDate)
        {
            int age = currentDate.Year - birthDate.Year;
          
           
            if (currentDate.Month < birthDate.Month || (currentDate.Month == birthDate.Month && currentDate.Day < birthDate.Day))
            {
                age--;
            }

            return age;
        }

        private void ButtonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}