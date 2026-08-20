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
    public partial class StudentForm : Form
    {
        public String Stdusername;
        public int st_id;
        public StudentForm()
        {
            InitializeComponent();
        }

        private void ButtonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LogoutButton_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Do you want to Logout?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Form1 form = new Form1();
                form.Show();
                this.Hide();
            }
        }
        private void StudentForm_Load(object sender, EventArgs e)
        {
            uC_ViewResult1.Visible = false;
            uC_taketest1.Visible = false;
        }

        private void TestButton_Click(object sender, EventArgs e)
        {
           
                uC_taketest1.Visible = true;
                uC_taketest1.BringToFront();
                uC_taketest1.StudentUsername = Stdusername;
            uC_taketest1.stdid = st_id;
           
          
        }

        private void uC_taketest1_Load(object sender, EventArgs e)
        {

        }

        private void ResultButton_Click(object sender, EventArgs e)
        {
            uC_ViewResult1.Visible = true;
            uC_ViewResult1.BringToFront();
        }
    }
}
