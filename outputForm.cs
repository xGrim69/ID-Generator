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
    public partial class outputForm : Form
    {
        public outputForm(Image profilePictureBox)
        {
            InitializeComponent();
            profilePic.Image = profilePictureBox;
            backPage.Hide();
            frontButton.Enabled = false;
            backButton.Enabled = true;
        }

        private void outputForm_Load(object sender, EventArgs e)
        {
            dateIssuedInfo.Text = ": " +  DateTime.Now.ToString("MM/dd/yyyy");
            studentNameLabel.Text = inputForm.studentName;
            trackStrandLabel.Text = inputForm.chosenTrack + " - " + inputForm.chosenStrand;
            studentLRNLabel.Text = "LRN-" + inputForm.studLRN.Substring(0, 4) + " " + inputForm.studLRN.Substring(4, 4) + " " + inputForm.studLRN.Substring(8, 4);
            studentAddressInfo.Text = inputForm.studentAddress;
            birthDate.Text = ": " + inputForm.birthDate;
            parentGuardianNameInfo.Text = inputForm.parentGuardianName;
            contactNumber.Text = inputForm.contactNumber;
            parentGuardianAddressInfo.Text = inputForm.parentGuardianAddress;
            signatureName.Text = inputForm.studentName;
            gradeLevelInfo.Text = "GRADE " + inputForm.gradeLevel + " - " + inputForm.sectionNumber;
        }

        private void frontButton_Click(object sender, EventArgs e)
        {
            backPage.Hide();
            frontButton.Enabled = false;
            backButton.Enabled = true;
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            backPage.Show();
            frontButton.Enabled = true;
            backButton.Enabled = false;
        }

        private void printButton_Click(object sender, EventArgs e)
        {
            string message = "Your ID has been printed! Congratulations!";
            MessageBoxButtons buttons = MessageBoxButtons.OK;
            DialogResult result = MessageBox.Show(message, "INPUT", buttons);
            if (result == DialogResult.OK)
            {
                printButton.Enabled = false;
            }
        }

        private void regenerateButton_Click(object sender, EventArgs e)
        {
            if (printButton.Enabled == true)
            {
                string message = "Your generated ID has not been printed. Do you want to proceed?";
                MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                DialogResult result = MessageBox.Show(message, "REGENERATE", buttons);
                if (result == DialogResult.Yes)
                {
                    this.Close();
                    inputForm inputform = new inputForm();
                    inputform.Show();
                }
                else
                {
                    printButton.Focus();
                }
            }
            else
            {
                this.Close();
                inputForm inputform = new inputForm();
                inputform.Show();
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            if (printButton.Enabled == true)
            {
                string message = "Your generated ID has not been printed. Do you want to proceed?";
                MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                DialogResult result = MessageBox.Show(message, "EXIT", buttons);
                if (result == DialogResult.Yes)
                {
                    this.Close();
                    loginForm loginform = new loginForm();
                    loginform.Show();
                }
                else
                {
                    printButton.Focus();
                }
            }
            else
            {
                string message = "Are you sure you want to exit?";
                MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                DialogResult result = MessageBox.Show(message, "INPUT", buttons);
                if (result == DialogResult.Yes)
                {
                    this.Close();
                    loginForm loginform = new loginForm();
                    loginform.Show();
                }
                else
                {
                    printButton.Focus();
                    if (printButton.Enabled == false)
                    {
                        regenerateButton.Focus();
                    }
                }
            }
        }
    }
}
