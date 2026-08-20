using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quiz_System.TeacherUc
{

    public partial class UC_Result : UserControl
    {
        SQL obj = new SQL();
        string query;
        public UC_Result()
        {
            InitializeComponent();
        }
        private void UC_Result_Load(object sender, EventArgs e)
        {
            NameComboBox.Items.Clear();
            NameComboBox.Items.Add("All Names");
            query = "select distinct Name from stdresult";
            DataSet ds = obj.getData(query);
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                NameComboBox.Items.Add(ds.Tables[0].Rows[i][0].ToString());
            }
        }
        private void GoButton_Click(object sender, EventArgs e)
        {

        }

        private void NameComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (NameComboBox.SelectedIndex != 0)
            {
                query = "select Name, Gender, Marks_Obtained,Questions_Attempted , Total_Questions from stdresult where Name='" + NameComboBox.Text + "'";
                DataSet ds = obj.getData(query);
                DataGridView1.DataSource = ds.Tables[0];
            }
            else
            {
                query = "select Name, Gender,Marks_Obtained, Questions_Attempted, Total_Questions from stdresult";
                DataSet ds = obj.getData(query);
                DataGridView1.DataSource = ds.Tables[0];
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            UC_Result_Load(this, null);
        }
    }
}

      
    
