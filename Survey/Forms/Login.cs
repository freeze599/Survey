//using Survey2_res.Services;
using Survey;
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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        Security security = new Security();

        private void btn_Login_Click(object sender, EventArgs e)
        {
            string username = txt_UserName.Text;
            string password = txt_Password.Text;
            if (username != "" && password != "")
            {
                Person person = security.AuthenticateUser(username, password);
                if (person != null)
                {
                    if (person.IsAdmin)
                    {
                        Main main = new Main();
                        main.Show();
                        this.Hide();
                    }
                    else
                    { 
                    lb_Error.Text = $"You do not have administrator rights. {Environment.NewLine}Student page will be impemented later...";
                    }
                }
            }
            else
            { 
            lb_Error.Text = "Please enter username and password.";
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {
            txt_UserName.Text = "ArnoldsA";
            txt_Password.Text = "Password1!";
        }
    }
}
