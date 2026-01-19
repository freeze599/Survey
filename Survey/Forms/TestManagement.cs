using Survey;
using Survey2_res.Lib;
using Survey2_res.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Survey2_res.Forms
{
    public partial class TestManagement : Form
    {
        private Main _mainForm;
        public TestManagement(Main main)
        {
            InitializeComponent();
            _mainForm = main;
        }
        Factory factory = new Factory();
        Helper helper = new Helper();
        private long currentTestId;
        private void btn_Back_Click(object sender, EventArgs e)
        {

            _mainForm.Show();
            _mainForm.Location = this.Location;
            this.Close();
        }

        private void TestManagement_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!_mainForm.Visible)
            {
                Application.Exit();
            }
        }

        private void btn_Process_Click(object sender, EventArgs e)
        {
            Test test = new Test
            {
                Name = txt_Name.Text,
                Duration = (short)(np_Duration.Value),
                Author = txt_Author.Text,
                CreateDate = DateTime.Now,
                IsActive = ckb_IsActive.Checked
            };
            factory.RegisterTest(test);
            ReloadTests();
        }
        private void ReloadTests()
        {
            List<TestView> tests = factory.GetAllTests();
            helper.ReloadGrid(gv_Tests, tests, new List<int> { 0 }, true, true);
        }
        private void ReloadQuestions(long testId)
        {
            List<Question> questions = factory.GetTestQuestions(testId);
            helper.ReloadGrid(gv_Question, questions, new List<int> { 0, 1, 8, 9 }, true, true);
            currentTestId = testId;
        }

        private void TestManagement_Load(object sender, EventArgs e)
        {
            ReloadTests();
            pn_Questions.Hide();
        }

        private void gv_Tests_SelectionChanged(object sender, EventArgs e)
        {
            TestView test = gv_Tests.CurrentRow.DataBoundItem as TestView;
            if (test != null)
            {
                pn_Questions.Show();
                ReloadQuestions(test.Id_Test);

            }
        }

        private void gv_Tests_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    TestView test = (TestView)gv_Tests.Rows[e.RowIndex].DataBoundItem;
                    if (e.ColumnIndex == gv_Tests.Columns["btnDelete"].Index)
                    {
                        TestDeleteAction(test);
                    }
                    else if (e.ColumnIndex == gv_Tests.Columns["btnUpdate"].Index)
                    {
                        TestUpdateAction(test);
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void TestDeleteAction(TestView test)
        {
            DialogResult result = MessageBox.Show($"Are you sure you want to delete test {test.Name}?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                bool isDeleted = factory.DeleteTest(test.Id_Test);
                if (isDeleted)
                {
                    ReloadTests();
                    MessageBox.Show("Test deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Failed to delete the test.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void TestUpdateAction(TestView test)
        {
            using (var testUpdateForm = new TestUpdate(test.Id_Test))
            {
                testUpdateForm.StartPosition = FormStartPosition.CenterParent;
                var result = testUpdateForm.ShowDialog(this);
                if (result == DialogResult.Abort)
                {
                    MessageBox.Show("Update failed!");
                }
                else if (result == DialogResult.OK)
                {
                    ReloadTests();
                }
            }
        }

        private void gv_Question_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    Question question = (Question)gv_Question.Rows[e.RowIndex].DataBoundItem;
                    if (e.ColumnIndex == gv_Question.Columns["btnDelete"].Index)
                    {
                        QuestionDeleteAction(question);
                    }
                    else if (e.ColumnIndex == gv_Question.Columns["btnUpdate"].Index)
                    {
                        UpdateQuestion(question);
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
        private void UpdateQuestion(Question question)
        {
            using (var questionUpdate = new QuestionOperation(question.Id_Test, question))
            {
                questionUpdate.StartPosition = FormStartPosition.CenterParent;
                var result = questionUpdate.ShowDialog(this);
                if (result == DialogResult.Abort)
                {
                    MessageBox.Show("Update failed!");
                }
                else if (result == DialogResult.OK)
                {
                    ReloadQuestions(currentTestId);
                }
            }
        }
        private void QuestionDeleteAction(Question question)
        {
            DialogResult result = MessageBox.Show($"Vai tiešām Tu vēlies dzēst?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {

                bool isDeleted = factory.DeleteQuestion(question.Id_Question);

                if (isDeleted)
                {
                    ReloadQuestions(question.Id_Test);

                }
                else
                {
                    MessageBox.Show("Kļūda, nesanāca izdzēst jautājumu, mēģini vēlreiz.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_AddQuestion_Click(object sender, EventArgs e)
        {
            using (var addQuestion= new QuestionOperation(currentTestId))
            {
                addQuestion.StartPosition = FormStartPosition.CenterParent;
                var result = addQuestion.ShowDialog(this);
                if (result == DialogResult.Abort)
                {
                    MessageBox.Show("Update failed!");
                }
                else if (result == DialogResult.OK)
                {
                    ReloadQuestions(currentTestId);
                }
            }
        }
    }
}
