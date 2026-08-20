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
    public partial class TeacherForm : Form
    {
        public TeacherForm()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void AddButton_Click(object sender, EventArgs e)
        {

        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {

        }

        private void EditButton_Click(object sender, EventArgs e)
        {

        }

        private void ResultButton_Click(object sender, EventArgs e)
        {

        }

        private void LogoutButton_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ButtonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void TeacherForm_Load(object sender, EventArgs e)
        {
            uC_AddQuestion1.Visible = false;
            uC_Update1.Visible = false;
            uC_Delete1.Visible = false;
            uC_Result1.Visible = false;
            
          
        }

        private void AddButton_Click_1(object sender, EventArgs e)
        {
            uC_AddQuestion1.Visible = true;
            uC_AddQuestion1.BringToFront();
         

        }

        private void uC_AddQuestion1_Load(object sender, EventArgs e)
        {

        }

        private void ButtonExit_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void EditButton_Click_1(object sender, EventArgs e)
        {
            uC_Update1.Visible = true;
            uC_Update1.BringToFront();

        }

        private void DelButton_Click(object sender, EventArgs e)
        {
            uC_Delete1.Visible = true;
            uC_Delete1.BringToFront();
        }

        private void ResultButton_Click_1(object sender, EventArgs e)
        {
            uC_Result1.Visible = true;
            uC_Result1.BringToFront();
        }

        private void LogoutButton_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to Logout?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Form1 form1 = new Form1();
                form1.Show();
                this.Hide();
            }
           
        }
    }
}
