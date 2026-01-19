using Survey;
using Survey2_res.Lib;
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
    public partial class QuestionOperation : Form
    {
        private readonly long _testId;
        private Question _question;
        private bool isInsert;
        public QuestionOperation(long testId, Question question = null)
        {
            InitializeComponent();
            _testId = testId;
            _question = question;
            if (question == null)
            {
                isInsert = true;
            }
            else
            {
                isInsert = false;
                txt_Question.Text = question.Question1;
                txt_Answer1.Text = question.Answer1;
                txt_Answer2.Text = question.Answer2;
                txt_Answer3.Text = question.Answer3;
                txt_Answer4.Text = question.Answer4;
                np_CorrectAnswer.Value = question.CorrectNr;
                btn_QuestionOperation.Text = "Update Question";
            }
        }
        Factory factory = new Factory();

        private void btn_QuestionOperation_Click(object sender, EventArgs e)
        {

            try
            {
                if (isInsert)

                {
                    Question newQuestion = new Question
                    {
                        Question1 = txt_Question.Text,
                        Answer1 = txt_Answer1.Text,
                        Answer2 = txt_Answer2.Text,
                        Answer3 = txt_Answer3.Text,
                        Answer4 = txt_Answer4.Text,
                        CorrectNr = (byte)np_CorrectAnswer.Value,
                        Id_Test = _testId
                    };
                    factory.RegisterQuestion(newQuestion);
                    
                }
                else
                {
                    _question.Question1 = txt_Question.Text;
                    _question.Answer1 = txt_Answer1.Text;
                    _question.Answer2 = txt_Answer2.Text;
                    _question.Answer3 = txt_Answer3.Text;
                    _question.Answer4 = txt_Answer4.Text;
                    _question.CorrectNr = (byte)np_CorrectAnswer.Value;
                    factory.UpdateQuestion(_question);
                    

                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex) { throw; }

        }

       
    }




}

