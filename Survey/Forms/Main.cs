using Survey2_res.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Survey2_res
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void btn_TestMng_Click(object sender, EventArgs e)
        {
            TestManagement testManagementForm = new TestManagement(this);
            testManagementForm.Show();
            testManagementForm.Location = this.Location;
            this.Hide();
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {

        }
    }
}
