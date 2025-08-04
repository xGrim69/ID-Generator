using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ID_GENERATOR
{
    public partial class loginForm : Form
    {
        public loginForm()
        {
            InitializeComponent();
            usernameBox.MaxLength = 15;
            passwordBox.MaxLength = 15;
            passwordBox.PasswordChar = '●';
            passwordShower.Checked = false;
        }

        private void passwordShower_CheckedChanged(object sender, EventArgs e)
        {
            if (passwordShower.Checked == true)
            {
                passwordBox.PasswordChar = '\0';
            }
            else
            {
                passwordBox.PasswordChar = '●';
            }
        }

        int attempts = 2;
        private void loginButton_Click(object sender, EventArgs e)
        {
            if (usernameBox.Text == "admin" && passwordBox.Text == "admin")
            {
                string message = "Welcome back Programmer Alvin!";
                MessageBoxButtons button = MessageBoxButtons.OK;
                DialogResult result = MessageBox.Show(message, "ADMIN", button);
                if (result == DialogResult.OK)
                {
                    this.Hide();
                    inputForm inputform = new inputForm();
                    inputform.Show();
                }
            }
            else if (usernameBox.Text == "" || passwordBox.Text == "")
            {
                string message = "Please input all required informations above and try again.";
                MessageBoxButtons button = MessageBoxButtons.OK;
                DialogResult result = MessageBox.Show(message, "ADMIN", button);
                if (result == DialogResult.OK)
                {
                    warningLabel.Hide();
                    usernameBox.Clear();
                    passwordBox.Clear();
                    passwordShower.Checked = false;
                    usernameBox.Focus();
                }
            }
            else
            {
                string message = "The username or password are prolly wrong. Please try again.\n" + attempts + " attempt(s) left.";
                MessageBoxButtons button = MessageBoxButtons.OK;
                DialogResult result = MessageBox.Show(message, "ADMIN", button);
                if (result == DialogResult.OK)
                {
                    warningLabel.Hide();
                    usernameBox.Clear();
                    passwordBox.Clear();
                    passwordShower.Checked = false;
                    usernameBox.Focus();
                }
                attempts--;
            }
            if (attempts == -1)
            {
                string terminationMessage = "You submitted 3 wrong entries. The program will now close.";
                MessageBoxButtons terminationButton = MessageBoxButtons.OK;
                DialogResult terminationResult = MessageBox.Show(terminationMessage, "ADMIN", terminationButton);
                if (terminationResult == DialogResult.OK)
                {
                    Application.Exit();
                }
            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            string terminationMessage = "Are you sure you want to close the application?";
            MessageBoxButtons terminationButton = MessageBoxButtons.YesNo;
            DialogResult terminationResult = MessageBox.Show(terminationMessage, "ADMIN", terminationButton);
            if (terminationResult == DialogResult.Yes)
            {
                Application.Exit();
            }
            else
            {
                warningLabel.Hide();
                usernameBox.Clear();
                passwordBox.Clear();
                passwordShower.Checked = false;
                usernameBox.Focus();
            }
        }
    }
}
