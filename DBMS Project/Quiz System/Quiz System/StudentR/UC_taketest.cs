using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;


namespace Quiz_System.Student
{
    public partial class UC_taketest : UserControl
    {
        SQL obj = new SQL();
        string query;
        DataTable questionsTable;
        int currentQuestionIndex = 0;
        int timeLimitInSeconds = 300;
        int timeRemaining;
        Timer timer;
        public string StudentUsername { get; set; }
        public int stdid { get; set; }
        public UC_taketest()
        {
            InitializeComponent();
            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += timer_Tick;
        }


        private void UC_taketest_Load(object sender, EventArgs e)
        {

            panel1.Visible = false;
            SetComboBox.Items.Clear();
            query = "select distinct qset from question";
            DataSet ds = obj.getData(query);
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                SetComboBox.Items.Add(ds.Tables[0].Rows[i][0].ToString());
            }

        }


        private void SetComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            TopicComboBox.Items.Clear();
            query = "select Topic from question where qset='" + SetComboBox.Text + "'";
            DataSet ds = obj.getData(query);
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                TopicComboBox.Items.Add(ds.Tables[0].Rows[i][0].ToString());
            }

        }
        private void TopicComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
        private bool HasTakenTest(string selectedSet, string selectedTopic)
        {
            string query = "SELECT 1 " +
                   "FROM stdresult " +
                   "WHERE Roll_No = (SELECT rollno FROM student WHERE username = '" + StudentUsername + "') " +
                   "AND Ques_Set = '" + selectedSet + "' AND Ques_Topic = '" + selectedTopic + "'";

            bool hasTakenTest = obj.Exists(query);

            if (hasTakenTest)
            {
                
                return true;
            }
            return false;
        }
            private void StartButton_Click(object sender, EventArgs e)
        {
            timeRemaining = timeLimitInSeconds;
            timer.Start();

            if (SetComboBox.SelectedIndex != -1 || TopicComboBox.SelectedIndex != -1)
            {
               

                if (HasTakenTest(SetComboBox.Text, TopicComboBox.Text))
                {
                    MessageBox.Show("You have already taken this test. You cannot retake the same test.", "Warning", MessageBoxButtons.OK);
                    return; 
                }



                LoadQuestions();
                DisplayCurrentQuestion();
                panel1.Visible = true;
                panel1.BringToFront();
                StartButton.Visible = false;
                SetComboBox.Visible = false;
                TopicComboBox.Visible = false;
                
            }
            else
            {
                MessageBox.Show("Select a set first", "Warning", MessageBoxButtons.OK);
            }
        }
        private void timer_Tick(object sender, EventArgs e)
        {

            TimeSpan timeSpan = TimeSpan.FromSeconds(timeRemaining);
            timerlabel.Text = timeSpan.ToString(@"mm\:ss");


            if (timeRemaining <= 0)
            {
                timer.Stop();
                FinishTest();
            }

            timeRemaining--;
        }



        private void LoadQuestions()
        {

            query = "select qno, ques, opA, opB, opC, opD, ans from question " +
                    "where qset='" + SetComboBox.Text + "' and Topic='" + TopicComboBox.Text + "'";
            DataSet ds = obj.getData(query);
            questionsTable = ds.Tables[0];
            currentQuestionIndex = 0;
        }

        private void DisplayCurrentQuestion()
        {
            if (currentQuestionIndex < questionsTable.Rows.Count)
            {
                DataRow currentQuestion = questionsTable.Rows[currentQuestionIndex];
                labelques.Text = currentQuestion["qno"].ToString();
                questionLabel.Text = currentQuestion["ques"].ToString();
                guna2RadioButton1.Text = currentQuestion["opA"].ToString();
                guna2RadioButton2.Text = currentQuestion["opB"].ToString();
                guna2RadioButton3.Text = currentQuestion["opC"].ToString();
                guna2RadioButton4.Text = currentQuestion["opD"].ToString();
            }
            else
            {
                timer.Stop();
                FinishTest();

            }
        }

        private void NextButton_Click(object sender, EventArgs e)
        {
            guna2RadioButton1.Checked = false;
            guna2RadioButton2.Checked = false;
            guna2RadioButton3.Checked = false;
            guna2RadioButton4.Checked = false;
            currentQuestionIndex++;
            DisplayCurrentQuestion();
        }

        private void FinishButton_Click(object sender, EventArgs e)
        {
            FinishTest();
        }


        private void FinishTest()
        {
            timer.Stop();
           
            int totalQuestions = questionsTable.Rows.Count;
            int questionsAttempted = currentQuestionIndex;
            int correctAnswers = CalculateCorrectAnswers();

            double percentage = (double)correctAnswers / totalQuestions * 100;
            int marksObtained = (int)Math.Round(percentage, MidpointRounding.AwayFromZero);

            if (MessageBox.Show($"Test Finished!\n\nTotal Questions: {totalQuestions}\nQuestions Attempted: {questionsAttempted}\nCorrect Answers: {correctAnswers}\nMarks Obtained: {marksObtained}",
                     "Test Result", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
            {
                if (MessageBox.Show("Navigating back", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                {
                    this.Hide();
                    
                }

            }
            SetComboBox.Visible = true;
            TopicComboBox.Visible = true;
            StartButton.Visible = true;
            SaveResultToDatabase(marksObtained, questionsAttempted, totalQuestions);
            UC_taketest_Load(this, null);

        }
        private int CalculateCorrectAnswers()
        {
            int correctAnswers = 0;

            
            foreach (DataRow question in questionsTable.Rows)
            {
                string correctAnswer = question["ans"].ToString(); 
                string selectedAnswer = GetSelectedAnswer();

                if (!string.IsNullOrEmpty(selectedAnswer) && selectedAnswer == correctAnswer)
                {
                    correctAnswers++;
                }
            }

            return correctAnswers;
        }

        private string GetSelectedAnswer()
        {
         
            if (guna2RadioButton1.Checked)
                return guna2RadioButton1.Text;
            else if (guna2RadioButton2.Checked)
                return guna2RadioButton2.Text;
            else if (guna2RadioButton3.Checked)
                return guna2RadioButton3.Text;
            else if (guna2RadioButton4.Checked)
                return guna2RadioButton4.Text;

            return string.Empty;
        }

        private void SaveResultToDatabase(int marksObtained, int questionsAttempted, int totalQuestions)
        {
            string query = "INSERT INTO stdresult (Roll_No,Name, Gender, Marks_Obtained, Questions_Attempted, Total_Questions, Ques_Set, Ques_Topic) " +
                           "SELECT s.rollno, s.Name, s.Gender, " +
                           $"'{marksObtained}', '{questionsAttempted}', '{totalQuestions}', " +
                           $"'{SetComboBox.Text}', '{TopicComboBox.Text}' " +
                           "FROM student s " +
                           "WHERE s.username = '" + StudentUsername + "'";
            obj.setData(query, "Result saved successfully!");
        }

        
        private void labelques_Click(object sender, EventArgs e)
        {

        }
    }
}