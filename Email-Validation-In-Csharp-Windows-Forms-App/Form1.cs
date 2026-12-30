using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace Email_Validation_In_Csharp_Windows_Forms_App
{
    public partial class Form1 : Form

    {
        public Form1()
        {
            InitializeComponent();
        }

        //use regix o veryfy the email
        string pattern = @"^([0-9a-zA-Z]([-\.\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\w]*[0-9a-zA-Z]\.)+[a-zA-Z]{2,9})$";

        private void usernameInput_Leave(object sender, EventArgs e)
        {
            if(Regex.IsMatch (usernameInput.Text , pattern) == false)
            {
                errorProviderEmail.SetError(this.usernameInput, "Please Enter  Valid Email");
                usernameInput.Focus();
                errorProviderEmail.Icon = Properties.Resources.cross_48;

            }
            else
            {
                errorProviderEmail.Icon = Properties.Resources.done_48;

            }

        }

        private void passwordInput_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(passwordInput .Text) == true )
            {
                passwordBox.Focus();


                errorProviderPass.SetError(this.passwordInput, "Please Enter Password");
                errorProviderPass.Icon = Properties.Resources.cross_48;

            }
            else
            {
                errorProviderPass.Icon = Properties.Resources.done_48;

            }
        }

        private void Loginbtn_Click(object sender, EventArgs e)
        {

            if (Regex.IsMatch(usernameInput.Text, pattern) == false)
            {
                errorProviderEmail.SetError(this.usernameInput, "Please Enter  Valid Email");
                usernameInput.Focus();
                errorProviderEmail.Icon = Properties.Resources.cross_48;

            }
            else if (String.IsNullOrEmpty(passwordInput.Text))
            {
                errorProviderPass.SetError(this.passwordInput, "please enter email");
                errorProviderPass.Icon = Properties.Resources.cross_48;
            }
            else
            {
                MessageBox.Show("(}--(WELCOME)--{)");
            }
        }
    }
}