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
    public partial class UC_Delete : UserControl
    {
        SQL obj = new SQL();
        string query;
        public UC_Delete()
        {
            InitializeComponent();
        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void UC_Delete_Load(object sender, EventArgs e)
        {
            ComboSet.Items.Clear();
            ComboSet.Items.Add("All Questions");
            query = "select distinct qset from question";
            DataSet ds = obj.getData(query);
            for(int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                ComboSet.Items.Add(ds.Tables[0].Rows[i][0].ToString());
            }
        }

        private void ComboSet_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ComboSet.SelectedIndex != 0)
            {
                query = "select Q_id,qno,ques,opA,opB,opC,opD,ans from question where qset='" + ComboSet.Text + "'";
                DataSet ds = obj.getData(query);
                DataGridView.DataSource = ds.Tables[0];
            }
            else
            {
                query = "select Q_id,qno,ques,opA,opB,opC,opD,ans from question";
                DataSet ds = obj.getData(query);
                DataGridView.DataSource = ds.Tables[0];
            }
        }

        int id;
        int quesno;
        private void DataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                id = int.Parse(DataGridView.Rows[e.RowIndex].Cells[0].Value.ToString());
                quesno= int.Parse(DataGridView.Rows[e.RowIndex].Cells[1].Value.ToString());

            }
            catch { }
        }

        private void DelButton_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to delete?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                query = "delete from question where id='" + id + "' and qno='" + quesno + "'";
                obj.setData(query, "Question Deleted");
                UC_Delete_Load(this, null);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            UC_Delete_Load(this, null);
        }
    }
}
