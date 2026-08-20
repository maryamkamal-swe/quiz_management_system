using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quiz_System.StudentR
{
    public partial class UC_ViewResult : UserControl
    {
        SQL obj = new SQL();
        string query;
        public UC_ViewResult()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void UC_ViewResult_Load(object sender, EventArgs e)
        {
            ComboBoxSet.Items.Clear();
            ComboBoxSet.Items.Add("All Sets");
            query = "select distinct qset from question";
            DataSet ds = obj.getData(query);
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                ComboBoxSet.Items.Add(ds.Tables[0].Rows[i][0].ToString());
            }
        }

        private void ComboBoxSet_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ComboBoxSet.SelectedIndex != 0)
            {
                query = "select Name, Gender,Ques_Topic Marks_Obtained,Questions_Attempted , Total_Questions from stdresult where Ques_Set='" + ComboBoxSet.Text + "'";
                DataSet ds = obj.getData(query);
                DataResult.DataSource = ds.Tables[0];
            }
            else
            {
                query = "select Name, Gender,Ques_Topic,Marks_Obtained, Questions_Attempted, Total_Questions from stdresult";
                DataSet ds = obj.getData(query);
                DataResult.DataSource = ds.Tables[0];
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            UC_ViewResult_Load(this, null);
        }
    }
    }
    

