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
    public partial class UC_AddQuestion : UserControl
    {
        SQL obj = new SQL();
        string query;
        DataSet ds;
        Int64 questionNo = 1;
        public UC_AddQuestion()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void UC_AddQuestion_Load(object sender, EventArgs e)
        {
            query = "select max(qset) from question";
            ds = obj.getData(query);
            if (ds.Tables[0].Rows.Count!=0 && ds.Tables[0].Rows[0][0].ToString() != "")
            {
                Int64 id = Int64.Parse(ds.Tables[0].Rows[0][0].ToString());
                SetTextBox.Text = (id + 1).ToString();
            }
            else
            {
                SetTextBox.Text = "1";
            }
            QuestionNolabel.Text=questionNo.ToString();
            Invalidlabel.Visible = false;
        }

        private void NextButton_Click(object sender, EventArgs e)
        {
            string qset = SetTextBox.Text;
            string qno = questionNo.ToString();
            string question = QuestionTextBox.Text;
            string op1 = Option1TextBox.Text;
            string op2 = Option2TextBox.Text;
            string op3 = Option3TextBox.Text;
            string op4 = Option4TextBox.Text;
            string ans = AnswerTextBox.Text;
            string topic = TopicTextBox.Text;
            query = "insert into question (qno,qset,ques,opA,opB,opC,opD,ans,Topic) values('" + qno + "','" + qset + "','" + question + "','" + op1 + "','" + op2 + "','" + op3 + "','" + op4 + "','" + ans + "','"+topic+"')";
            obj.setData(query, "Question Added Successfully");
            clear();
            questionNo++;
            QuestionNolabel.Text = questionNo.ToString();
         }
        public void clear()
        {
            QuestionTextBox.Clear();
            Option1TextBox.Clear();
            Option2TextBox.Clear();
            Option3TextBox.Clear();
            Option4TextBox.Clear();
            AnswerTextBox.Clear();
            TopicTextBox.Clear();
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Current data will be lost", "Warning",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)== DialogResult.Yes)
            {
                clear();
            }
        }

        private void FinishButton_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Change to New Set?","Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes){
                SetTextBox.Text = (Int64.Parse(SetTextBox.Text.ToString()) + 1).ToString();
                QuestionNolabel.Text = "1";
            }
        }

        private void SetTextBox_TextChanged(object sender, EventArgs e)
        {
            if (SetTextBox.Text != "")
            {
                clear();
                query = "select qno from question where qset ='" + SetTextBox.Text + "'";
                ds = obj.getData(query);
                if (ds.Tables[0].Rows.Count != 0 && ds.Tables[0].Rows[0][0].ToString() != "")
                {
                    QuestionNolabel.Text = (ds.Tables[0].Rows.Count + 1).ToString();
                    questionNo = Int64.Parse(QuestionNolabel.Text.ToString());
                    Invalidlabel.Visible = false;
                }
                else
                {
                    QuestionNolabel.Text = "1";
                    questionNo = Int64.Parse(QuestionNolabel.Text.ToString());
                    Invalidlabel.Visible = true;
                }
                Invalidlabel.Visible = false;
            }
        }
    }
}
