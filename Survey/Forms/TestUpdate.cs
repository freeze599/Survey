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
    public partial class TestUpdate : Form
    {
        private static long _id_Test;
        private Test UpdatableTest { get; set; }
        public TestUpdate(long id_Test)
        {
            _id_Test = id_Test;
            InitializeComponent();
        }
        static Factory factory = new Factory();
        private void btn_TestUpdate_Click(object sender, EventArgs e)
        {
            UpdatableTest.Name = txt_Name.Text;
            UpdatableTest.Duration = (short)(np_Duration.Value);
            UpdatableTest.Author = txt_Author.Text;
            UpdatableTest.CreateDate = DateTime.Now;
            if (factory.UpdateTest(UpdatableTest))
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                this.DialogResult = DialogResult.Abort;
            }
            this.Close();
        }

        private void TestUpdate_Load(object sender, EventArgs e)
        {
            UpdatableTest = factory.GetTestById(_id_Test);
            txt_Name.Text = UpdatableTest.Name;
            np_Duration.Value = (decimal)UpdatableTest.Duration;
            txt_Author.Text = UpdatableTest.Author;
            ckb_IsActive.Checked = UpdatableTest.IsActive;
        }
    }
}