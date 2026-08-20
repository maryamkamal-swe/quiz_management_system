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
    public partial class UC_Update : UserControl
    {
        SQL obj = new SQL();
        String query;
        public UC_Update()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void UC_Update_Load(object sender, EventArgs e)
        {
            ComboSet.Items.Clear();
            query = "select distinct qset from question";
            DataSet ds = obj.getData(query);
            for(int i = 0; i< ds.Tables[0].Rows.Count; i++)
            {
                ComboSet.Items.Add(ds.Tables[0].Rows[i][0].ToString());
            }
        }

        private void ComboSet_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboQues.Items.Clear();
            query = "select qno from question where qset='" + ComboSet.Text + "'";
            DataSet ds = obj.getData(query);
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                ComboQues.Items.Add(ds.Tables[0].Rows[i][0].ToString());
            }
        }

        private void ComboQues_SelectedIndexChanged(object sender, EventArgs e)
        {
            query= "select ques,opA,opB,opC,opD,ans from question where qset='"+ComboSet.Text+"' and qno='"+ComboQues.Text+"'";
            DataSet ds = obj.getData(query);
            QuesTextBox.Text = ds.Tables[0].Rows[0][0].ToString();
            Option1TextBox.Text = ds.Tables[0].Rows[0][1].ToString();
            Option2TextBox.Text = ds.Tables[0].Rows[0][2].ToString();
            Option3TextBox.Text= ds.Tables[0].Rows[0][3].ToString();
            Option4TextBox.Text = ds.Tables[0].Rows[0][4].ToString();
            AnsTextBox.Text = ds.Tables[0].Rows[0][5].ToString();

        }
        public void clear()
        {
            ComboSet.SelectedIndex = -1;
            ComboQues.SelectedIndex = -1;
            QuesTextBox.Clear();
            Option1TextBox.Clear();
            Option2TextBox.Clear();
            Option3TextBox.Clear();
            Option4TextBox.Clear();
            AnsTextBox.Clear();
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            if (ComboQues.SelectedIndex != -1)
            {

                string qset = ComboSet.Text;
                string qno = ComboQues.Text;
                string question = QuesTextBox.Text;
                string op1 = Option1TextBox.Text;
                string op2 = Option2TextBox.Text;
                string op3 = Option3TextBox.Text;
                string op4 = Option4TextBox.Text;
                string ans = AnsTextBox.Text;
                query = "update question set ques='" + question + "', opA='" + op1 + "', opB='" + op2 + "', opC='" + op3 + "', opD='" + op4 + "',ans='" + ans + "' where qset= '"+qset+"' and qno='"+qno+"'";
                obj.setData(query, "Question No:" + qno + "\n from Question Set" + qset + "\n has been updated");
            }
            else
            {
                MessageBox.Show("No Questions Selected","Warning",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            UC_Update_Load(this, null);
        }
    }
}
