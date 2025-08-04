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
    public partial class inputForm : Form
    {
        public inputForm()
        {
            InitializeComponent();
            profilePicBox.Hide();
            studentLRN.MaxLength = 12;
        }
        string monthNum;
        public static string studentName = "", studentAddress = "", parentGuardianName = "", parentGuardianAddress = "", contactNumber = "", birthDate = "", chosenTrack = "", chosenStrand = "", gradeLevel = "", sectionNumber = "", studLRN = "";

        private void profilePic_Click(object sender, EventArgs e)
        {
            OpenFileDialog opnfd = new OpenFileDialog();
            opnfd.Filter = "Image Files (*.jpg;*.jpeg;.*.gif;)|*.jpg;*.jpeg;.*.gif;";
            if (opnfd.ShowDialog() == DialogResult.OK)
            {
                profilePicBox.Image = new Bitmap(opnfd.FileName);
                parentGuardianAddressBox.Focus();
            }
        }

        private void sameAddressConfirmation_CheckedChanged(object sender, EventArgs e)
        {
            if (sameAddressConfirmation.Checked == true)
            {
                parentGuardianAddressBox.Text = studAddressBox.Text;
                contactInfo.Focus();
            }
            else
            {
                parentGuardianAddressBox.Clear();
                parentGuardianAddressBox.Focus();
            }
        }

        private void monthBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (monthBox.SelectedIndex == 0)
            {
                dayBox.Items.Clear();
                monthNum = "01";
                dayBox.Text = "1";
                dayBox.Items.Add("1");
                dayBox.Items.Add("2");
                dayBox.Items.Add("3");
                dayBox.Items.Add("4");
                dayBox.Items.Add("5");
                dayBox.Items.Add("6");
                dayBox.Items.Add("7");
                dayBox.Items.Add("8");
                dayBox.Items.Add("9");
                dayBox.Items.Add("10");
                dayBox.Items.Add("11");
                dayBox.Items.Add("12");
                dayBox.Items.Add("13");
                dayBox.Items.Add("14");
                dayBox.Items.Add("15");
                dayBox.Items.Add("16");
                dayBox.Items.Add("17");
                dayBox.Items.Add("18");
                dayBox.Items.Add("19");
                dayBox.Items.Add("20");
                dayBox.Items.Add("21");
                dayBox.Items.Add("22");
                dayBox.Items.Add("23");
                dayBox.Items.Add("24");
                dayBox.Items.Add("25");
                dayBox.Items.Add("26");
                dayBox.Items.Add("27");
                dayBox.Items.Add("28");
                dayBox.Items.Add("29");
                dayBox.Items.Add("30");
                dayBox.Items.Add("31");
            }
            else if (monthBox.SelectedIndex == 1)
            {
                dayBox.Items.Clear();
                monthNum = "02";
                dayBox.Text = "1";
                dayBox.Items.Add("1");
                dayBox.Items.Add("2");
                dayBox.Items.Add("3");
                dayBox.Items.Add("4");
                dayBox.Items.Add("5");
                dayBox.Items.Add("6");
                dayBox.Items.Add("7");
                dayBox.Items.Add("8");
                dayBox.Items.Add("9");
                dayBox.Items.Add("10");
                dayBox.Items.Add("11");
                dayBox.Items.Add("12");
                dayBox.Items.Add("13");
                dayBox.Items.Add("14");
                dayBox.Items.Add("15");
                dayBox.Items.Add("16");
                dayBox.Items.Add("17");
                dayBox.Items.Add("18");
                dayBox.Items.Add("19");
                dayBox.Items.Add("20");
                dayBox.Items.Add("21");
                dayBox.Items.Add("22");
                dayBox.Items.Add("23");
                dayBox.Items.Add("24");
                dayBox.Items.Add("25");
                dayBox.Items.Add("26");
                dayBox.Items.Add("27");
                dayBox.Items.Add("28");
                if (yearBox.SelectedIndex == 1 || yearBox.SelectedIndex == 5 || yearBox.SelectedIndex == 9 || yearBox.SelectedIndex == 13 || yearBox.SelectedIndex == 17 || yearBox.SelectedIndex == 21 || yearBox.SelectedIndex == 25 || yearBox.SelectedIndex == 29 || yearBox.SelectedIndex == 33 || yearBox.SelectedIndex == 37 || yearBox.SelectedIndex == 41 || yearBox.SelectedIndex == 45 || yearBox.SelectedIndex == 49 || yearBox.SelectedIndex == 53 || yearBox.SelectedIndex == 57 || yearBox.SelectedIndex == 61 || yearBox.SelectedIndex == 65 || yearBox.SelectedIndex == 69 || yearBox.SelectedIndex == 73 || yearBox.SelectedIndex == 77 || yearBox.SelectedIndex == 81)
                {
                    dayBox.Focus();
                    dayBox.Items.Clear();
                    dayBox.Text = "1";
                    dayBox.Items.Add("1");
                    dayBox.Items.Add("2");
                    dayBox.Items.Add("3");
                    dayBox.Items.Add("4");
                    dayBox.Items.Add("5");
                    dayBox.Items.Add("6");
                    dayBox.Items.Add("7");
                    dayBox.Items.Add("8");
                    dayBox.Items.Add("9");
                    dayBox.Items.Add("10");
                    dayBox.Items.Add("11");
                    dayBox.Items.Add("12");
                    dayBox.Items.Add("13");
                    dayBox.Items.Add("14");
                    dayBox.Items.Add("15");
                    dayBox.Items.Add("16");
                    dayBox.Items.Add("17");
                    dayBox.Items.Add("18");
                    dayBox.Items.Add("19");
                    dayBox.Items.Add("20");
                    dayBox.Items.Add("21");
                    dayBox.Items.Add("22");
                    dayBox.Items.Add("23");
                    dayBox.Items.Add("24");
                    dayBox.Items.Add("25");
                    dayBox.Items.Add("26");
                    dayBox.Items.Add("27");
                    dayBox.Items.Add("28");
                    dayBox.Items.Add("29");
                }
            }
            else if (monthBox.SelectedIndex == 2)
            {
                dayBox.Items.Clear();
                monthNum = "03";
                dayBox.Text = "1";
                dayBox.Items.Add("1");
                dayBox.Items.Add("2");
                dayBox.Items.Add("3");
                dayBox.Items.Add("4");
                dayBox.Items.Add("5");
                dayBox.Items.Add("6");
                dayBox.Items.Add("7");
                dayBox.Items.Add("8");
                dayBox.Items.Add("9");
                dayBox.Items.Add("10");
                dayBox.Items.Add("11");
                dayBox.Items.Add("12");
                dayBox.Items.Add("13");
                dayBox.Items.Add("14");
                dayBox.Items.Add("15");
                dayBox.Items.Add("16");
                dayBox.Items.Add("17");
                dayBox.Items.Add("18");
                dayBox.Items.Add("19");
                dayBox.Items.Add("20");
                dayBox.Items.Add("21");
                dayBox.Items.Add("22");
                dayBox.Items.Add("23");
                dayBox.Items.Add("24");
                dayBox.Items.Add("25");
                dayBox.Items.Add("26");
                dayBox.Items.Add("27");
                dayBox.Items.Add("28");
                dayBox.Items.Add("29");
                dayBox.Items.Add("30");
                dayBox.Items.Add("31");
            }
            else if (monthBox.SelectedIndex == 3)
            {
                dayBox.Items.Clear();
                monthNum = "04";
                dayBox.Text = "1";
                dayBox.Items.Add("1");
                dayBox.Items.Add("2");
                dayBox.Items.Add("3");
                dayBox.Items.Add("4");
                dayBox.Items.Add("5");
                dayBox.Items.Add("6");
                dayBox.Items.Add("7");
                dayBox.Items.Add("8");
                dayBox.Items.Add("9");
                dayBox.Items.Add("10");
                dayBox.Items.Add("11");
                dayBox.Items.Add("12");
                dayBox.Items.Add("13");
                dayBox.Items.Add("14");
                dayBox.Items.Add("15");
                dayBox.Items.Add("16");
                dayBox.Items.Add("17");
                dayBox.Items.Add("18");
                dayBox.Items.Add("19");
                dayBox.Items.Add("20");
                dayBox.Items.Add("21");
                dayBox.Items.Add("22");
                dayBox.Items.Add("23");
                dayBox.Items.Add("24");
                dayBox.Items.Add("25");
                dayBox.Items.Add("26");
                dayBox.Items.Add("27");
                dayBox.Items.Add("28");
                dayBox.Items.Add("29");
                dayBox.Items.Add("30");
            }
            else if (monthBox.SelectedIndex == 4)
            {
                dayBox.Items.Clear();
                monthNum = "05";
                dayBox.Text = "1";
                dayBox.Items.Add("1");
                dayBox.Items.Add("2");
                dayBox.Items.Add("3");
                dayBox.Items.Add("4");
                dayBox.Items.Add("5");
                dayBox.Items.Add("6");
                dayBox.Items.Add("7");
                dayBox.Items.Add("8");
                dayBox.Items.Add("9");
                dayBox.Items.Add("10");
                dayBox.Items.Add("11");
                dayBox.Items.Add("12");
                dayBox.Items.Add("13");
                dayBox.Items.Add("14");
                dayBox.Items.Add("15");
                dayBox.Items.Add("16");
                dayBox.Items.Add("17");
                dayBox.Items.Add("18");
                dayBox.Items.Add("19");
                dayBox.Items.Add("20");
                dayBox.Items.Add("21");
                dayBox.Items.Add("22");
                dayBox.Items.Add("23");
                dayBox.Items.Add("24");
                dayBox.Items.Add("25");
                dayBox.Items.Add("26");
                dayBox.Items.Add("27");
                dayBox.Items.Add("28");
                dayBox.Items.Add("29");
                dayBox.Items.Add("30");
                dayBox.Items.Add("31");
            }
            else if (monthBox.SelectedIndex == 5)
            {
                dayBox.Items.Clear();
                monthNum = "06";
                dayBox.Text = "1";
                dayBox.Items.Add("1");
                dayBox.Items.Add("2");
                dayBox.Items.Add("3");
                dayBox.Items.Add("4");
                dayBox.Items.Add("5");
                dayBox.Items.Add("6");
                dayBox.Items.Add("7");
                dayBox.Items.Add("8");
                dayBox.Items.Add("9");
                dayBox.Items.Add("10");
                dayBox.Items.Add("11");
                dayBox.Items.Add("12");
                dayBox.Items.Add("13");
                dayBox.Items.Add("14");
                dayBox.Items.Add("15");
                dayBox.Items.Add("16");
                dayBox.Items.Add("17");
                dayBox.Items.Add("18");
                dayBox.Items.Add("19");
                dayBox.Items.Add("20");
                dayBox.Items.Add("21");
                dayBox.Items.Add("22");
                dayBox.Items.Add("23");
                dayBox.Items.Add("24");
                dayBox.Items.Add("25");
                dayBox.Items.Add("26");
                dayBox.Items.Add("27");
                dayBox.Items.Add("28");
                dayBox.Items.Add("29");
                dayBox.Items.Add("30");
            }
            else if (monthBox.SelectedIndex == 6)
            {
                dayBox.Items.Clear();
                monthNum = "07";
                dayBox.Text = "1";
                dayBox.Items.Add("1");
                dayBox.Items.Add("2");
                dayBox.Items.Add("3");
                dayBox.Items.Add("4");
                dayBox.Items.Add("5");
                dayBox.Items.Add("6");
                dayBox.Items.Add("7");
                dayBox.Items.Add("8");
                dayBox.Items.Add("9");
                dayBox.Items.Add("10");
                dayBox.Items.Add("11");
                dayBox.Items.Add("12");
                dayBox.Items.Add("13");
                dayBox.Items.Add("14");
                dayBox.Items.Add("15");
                dayBox.Items.Add("16");
                dayBox.Items.Add("17");
                dayBox.Items.Add("18");
                dayBox.Items.Add("19");
                dayBox.Items.Add("20");
                dayBox.Items.Add("21");
                dayBox.Items.Add("22");
                dayBox.Items.Add("23");
                dayBox.Items.Add("24");
                dayBox.Items.Add("25");
                dayBox.Items.Add("26");
                dayBox.Items.Add("27");
                dayBox.Items.Add("28");
                dayBox.Items.Add("29");
                dayBox.Items.Add("30");
                dayBox.Items.Add("31");
            }
            else if (monthBox.SelectedIndex == 7)
            {
                dayBox.Items.Clear();
                monthNum = "08";
                dayBox.Text = "1";
                dayBox.Items.Add("1");
                dayBox.Items.Add("2");
                dayBox.Items.Add("3");
                dayBox.Items.Add("4");
                dayBox.Items.Add("5");
                dayBox.Items.Add("6");
                dayBox.Items.Add("7");
                dayBox.Items.Add("8");
                dayBox.Items.Add("9");
                dayBox.Items.Add("10");
                dayBox.Items.Add("11");
                dayBox.Items.Add("12");
                dayBox.Items.Add("13");
                dayBox.Items.Add("14");
                dayBox.Items.Add("15");
                dayBox.Items.Add("16");
                dayBox.Items.Add("17");
                dayBox.Items.Add("18");
                dayBox.Items.Add("19");
                dayBox.Items.Add("20");
                dayBox.Items.Add("21");
                dayBox.Items.Add("22");
                dayBox.Items.Add("23");
                dayBox.Items.Add("24");
                dayBox.Items.Add("25");
                dayBox.Items.Add("26");
                dayBox.Items.Add("27");
                dayBox.Items.Add("28");
                dayBox.Items.Add("29");
                dayBox.Items.Add("30");
                dayBox.Items.Add("31");
            }
            else if (monthBox.SelectedIndex == 8)
            {
                dayBox.Items.Clear();
                monthNum = "09";
                dayBox.Text = "1";
                dayBox.Items.Add("1");
                dayBox.Items.Add("2");
                dayBox.Items.Add("3");
                dayBox.Items.Add("4");
                dayBox.Items.Add("5");
                dayBox.Items.Add("6");
                dayBox.Items.Add("7");
                dayBox.Items.Add("8");
                dayBox.Items.Add("9");
                dayBox.Items.Add("10");
                dayBox.Items.Add("11");
                dayBox.Items.Add("12");
                dayBox.Items.Add("13");
                dayBox.Items.Add("14");
                dayBox.Items.Add("15");
                dayBox.Items.Add("16");
                dayBox.Items.Add("17");
                dayBox.Items.Add("18");
                dayBox.Items.Add("19");
                dayBox.Items.Add("20");
                dayBox.Items.Add("21");
                dayBox.Items.Add("22");
                dayBox.Items.Add("23");
                dayBox.Items.Add("24");
                dayBox.Items.Add("25");
                dayBox.Items.Add("26");
                dayBox.Items.Add("27");
                dayBox.Items.Add("28");
                dayBox.Items.Add("29");
                dayBox.Items.Add("30");
            }
            else if (monthBox.SelectedIndex == 9)
            {
                dayBox.Items.Clear();
                monthNum = "10";
                dayBox.Text = "1";
                dayBox.Items.Add("1");
                dayBox.Items.Add("2");
                dayBox.Items.Add("3");
                dayBox.Items.Add("4");
                dayBox.Items.Add("5");
                dayBox.Items.Add("6");
                dayBox.Items.Add("7");
                dayBox.Items.Add("8");
                dayBox.Items.Add("9");
                dayBox.Items.Add("10");
                dayBox.Items.Add("11");
                dayBox.Items.Add("12");
                dayBox.Items.Add("13");
                dayBox.Items.Add("14");
                dayBox.Items.Add("15");
                dayBox.Items.Add("16");
                dayBox.Items.Add("17");
                dayBox.Items.Add("18");
                dayBox.Items.Add("19");
                dayBox.Items.Add("20");
                dayBox.Items.Add("21");
                dayBox.Items.Add("22");
                dayBox.Items.Add("23");
                dayBox.Items.Add("24");
                dayBox.Items.Add("25");
                dayBox.Items.Add("26");
                dayBox.Items.Add("27");
                dayBox.Items.Add("28");
                dayBox.Items.Add("29");
                dayBox.Items.Add("30");
                dayBox.Items.Add("31");
            }
            else if (monthBox.SelectedIndex == 10)
            {
                dayBox.Items.Clear();
                monthNum = "11";
                dayBox.Text = "1";
                dayBox.Items.Add("1");
                dayBox.Items.Add("2");
                dayBox.Items.Add("3");
                dayBox.Items.Add("4");
                dayBox.Items.Add("5");
                dayBox.Items.Add("6");
                dayBox.Items.Add("7");
                dayBox.Items.Add("8");
                dayBox.Items.Add("9");
                dayBox.Items.Add("10");
                dayBox.Items.Add("11");
                dayBox.Items.Add("12");
                dayBox.Items.Add("13");
                dayBox.Items.Add("14");
                dayBox.Items.Add("15");
                dayBox.Items.Add("16");
                dayBox.Items.Add("17");
                dayBox.Items.Add("18");
                dayBox.Items.Add("19");
                dayBox.Items.Add("20");
                dayBox.Items.Add("21");
                dayBox.Items.Add("22");
                dayBox.Items.Add("23");
                dayBox.Items.Add("24");
                dayBox.Items.Add("25");
                dayBox.Items.Add("26");
                dayBox.Items.Add("27");
                dayBox.Items.Add("28");
                dayBox.Items.Add("29");
                dayBox.Items.Add("30");
            }
            else
            {
                dayBox.Items.Clear();
                monthNum = "12";
                dayBox.Text = "1";
                dayBox.Items.Add("1");
                dayBox.Items.Add("2");
                dayBox.Items.Add("3");
                dayBox.Items.Add("4");
                dayBox.Items.Add("5");
                dayBox.Items.Add("6");
                dayBox.Items.Add("7");
                dayBox.Items.Add("8");
                dayBox.Items.Add("9");
                dayBox.Items.Add("10");
                dayBox.Items.Add("11");
                dayBox.Items.Add("12");
                dayBox.Items.Add("13");
                dayBox.Items.Add("14");
                dayBox.Items.Add("15");
                dayBox.Items.Add("16");
                dayBox.Items.Add("17");
                dayBox.Items.Add("18");
                dayBox.Items.Add("19");
                dayBox.Items.Add("20");
                dayBox.Items.Add("21");
                dayBox.Items.Add("22");
                dayBox.Items.Add("23");
                dayBox.Items.Add("24");
                dayBox.Items.Add("25");
                dayBox.Items.Add("26");
                dayBox.Items.Add("27");
                dayBox.Items.Add("28");
                dayBox.Items.Add("29");
                dayBox.Items.Add("30");
                dayBox.Items.Add("31");
            }
        }

        private void yearBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (monthBox.SelectedIndex == 1)
            {
                if (yearBox.SelectedIndex == 1 || yearBox.SelectedIndex == 5 || yearBox.SelectedIndex == 9 || yearBox.SelectedIndex == 13 || yearBox.SelectedIndex == 17 || yearBox.SelectedIndex == 21 || yearBox.SelectedIndex == 25 || yearBox.SelectedIndex == 29 || yearBox.SelectedIndex == 33 || yearBox.SelectedIndex == 37 || yearBox.SelectedIndex == 41 || yearBox.SelectedIndex == 45 || yearBox.SelectedIndex == 49 || yearBox.SelectedIndex == 53 || yearBox.SelectedIndex == 57 || yearBox.SelectedIndex == 61 || yearBox.SelectedIndex == 65 || yearBox.SelectedIndex == 69 || yearBox.SelectedIndex == 73 || yearBox.SelectedIndex == 77 || yearBox.SelectedIndex == 81)
                {
                    dayBox.Focus();
                    dayBox.Items.Clear();
                    dayBox.Text = "1";
                    dayBox.Items.Add("1");
                    dayBox.Items.Add("2");
                    dayBox.Items.Add("3");
                    dayBox.Items.Add("4");
                    dayBox.Items.Add("5");
                    dayBox.Items.Add("6");
                    dayBox.Items.Add("7");
                    dayBox.Items.Add("8");
                    dayBox.Items.Add("9");
                    dayBox.Items.Add("10");
                    dayBox.Items.Add("11");
                    dayBox.Items.Add("12");
                    dayBox.Items.Add("13");
                    dayBox.Items.Add("14");
                    dayBox.Items.Add("15");
                    dayBox.Items.Add("16");
                    dayBox.Items.Add("17");
                    dayBox.Items.Add("18");
                    dayBox.Items.Add("19");
                    dayBox.Items.Add("20");
                    dayBox.Items.Add("21");
                    dayBox.Items.Add("22");
                    dayBox.Items.Add("23");
                    dayBox.Items.Add("24");
                    dayBox.Items.Add("25");
                    dayBox.Items.Add("26");
                    dayBox.Items.Add("27");
                    dayBox.Items.Add("28");
                    dayBox.Items.Add("29");
                }
                else
                {
                    dayBox.Items.Clear();
                    dayBox.Text = "1";
                    dayBox.Items.Add("1");
                    dayBox.Items.Add("2");
                    dayBox.Items.Add("3");
                    dayBox.Items.Add("4");
                    dayBox.Items.Add("5");
                    dayBox.Items.Add("6");
                    dayBox.Items.Add("7");
                    dayBox.Items.Add("8");
                    dayBox.Items.Add("9");
                    dayBox.Items.Add("10");
                    dayBox.Items.Add("11");
                    dayBox.Items.Add("12");
                    dayBox.Items.Add("13");
                    dayBox.Items.Add("14");
                    dayBox.Items.Add("15");
                    dayBox.Items.Add("16");
                    dayBox.Items.Add("17");
                    dayBox.Items.Add("18");
                    dayBox.Items.Add("19");
                    dayBox.Items.Add("20");
                    dayBox.Items.Add("21");
                    dayBox.Items.Add("22");
                    dayBox.Items.Add("23");
                    dayBox.Items.Add("24");
                    dayBox.Items.Add("25");
                    dayBox.Items.Add("26");
                    dayBox.Items.Add("27");
                    dayBox.Items.Add("28");
                }
            }
        }

        private void trackBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (trackBox.SelectedIndex == 0)
            {
                strandBox.Items.Clear();
                strandBox.Items.Add("STEM");
                strandBox.Items.Add("ABM");
                strandBox.Items.Add("HUMSS");
                strandBox.Items.Add("GAS");
                strandBox.Text = "STEM";
            }
            else if (trackBox.SelectedIndex == 1)
            {
                strandBox.Items.Clear();
                strandBox.Items.Add("ICT");
                strandBox.Items.Add("HE");
                strandBox.Items.Add("INDUSTRIAL ARTS");
                strandBox.Items.Add("AGRI-FISHERY");
                strandBox.Text = "ICT";
            }
            else if (trackBox.SelectedIndex == 2)
            {
                strandBox.Items.Clear();
                strandBox.Items.Add("ADT");
                strandBox.Text = "ADT";
            }
            else
            {
                strandBox.Items.Clear();
                strandBox.Items.Add("SPORTS");
                strandBox.Text = "SPORTS";
            }
        }

        private void studentLRN_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((!char.IsNumber(e.KeyChar)) && (!char.IsControl(e.KeyChar)))
            {
                e.Handled = true;
            }
            else
            {
                e.Handled = false;
            }
        }

        private void contactInfo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((!char.IsNumber(e.KeyChar)) && (!char.IsControl(e.KeyChar)))
            {
                e.Handled = true;
            }
            else
            {
                e.Handled = false;
            }
        }

        private void generateButton_Click(object sender, EventArgs e)
        {
            studentName = studentFirstNameBox.Text + " " + studentMiddleNameBox.Text.Substring(0, 1) + ". " + studentLastNameBox.Text;
            studentAddress = studAddressBox.Text;
            parentGuardianName = parentGuardianFirstNameBox.Text + " " + parentGuardianLastNameBox.Text;
            parentGuardianAddress = parentGuardianAddressBox.Text;
            contactNumber = contactInfo.Text;
            birthDate = monthNum + "/" + dayBox.Text + "/" + yearBox.Text;
            chosenTrack = trackBox.Text;
            chosenStrand = strandBox.Text;
            gradeLevel = gradeBox.Text;
            sectionNumber = sectionBox.Text;
            studLRN = studentLRN.Text;

            if (studentLastNameBox.Text == "" || studentFirstNameBox.Text == "" || studentMiddleNameBox.Text == "" || studAddressBox.Text == "" || parentGuardianLastNameBox.Text == "" || parentGuardianFirstNameBox.Text == "" || parentGuardianAddressBox.Text == "" || contactInfo.Text == "" || profilePicBox.Image == null || trackBox.Text == "--Select--" || trackBox.Text == "" || strandBox.Text == "--Select--" || strandBox.Text == "" || gradeBox.Text == "" || sectionBox.Text == "" || studentLRN.Text == "")
            {
                string message1 = "Please put all required informations and try again.";
                MessageBoxButtons buttons1 = MessageBoxButtons.OK;
                DialogResult result1 = MessageBox.Show(message1, "INPUT", buttons1);
                if (result1 == DialogResult.OK)
                {
                    studentLastNameBox.Focus();
                }
            }
            else
            {
                string message2 = "Are you sure about these informations?";
                MessageBoxButtons buttons2 = MessageBoxButtons.YesNo;
                DialogResult result2 = MessageBox.Show(message2, "INPUT", buttons2);
                if (result2 == DialogResult.Yes)
                {
                    this.Hide();
                    outputForm outputform = new outputForm(profilePicBox.Image);
                    outputform.Show();
                }
                else
                {
                    studentLastNameBox.Focus();
                }
            }
        }

        private void resetButton_Click(object sender, EventArgs e)
        {
            studentLastNameBox.Clear();
            studentFirstNameBox.Clear();
            studentMiddleNameBox.Clear();
            studAddressBox.Clear();
            parentGuardianLastNameBox.Clear();
            parentGuardianFirstNameBox.Clear();
            profilePicBox.Image = null;
            parentGuardianAddressBox.Clear();
            sameAddressConfirmation.Checked = false;
            contactInfo.Clear();
            monthBox.Text = "--Month--";
            dayBox.Text = "--Day--";
            yearBox.Text = "--Year--";
            trackBox.Text = "--Track--";
            strandBox.Text = "--Strand--";
            gradeBox.Clear();
            sectionBox.Clear();
            studentLRN.Clear();
            studentLastNameBox.Focus();
        }

        private void logOutButton_Click(object sender, EventArgs e)
        {
            string message = "Are you sure you want to log out?";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, "LOGOUT", buttons);
            if (result == DialogResult.Yes)
            {
                this.Close();
                loginForm loginform = new loginForm();
                loginform.Show();
            }
            else
            {
                studentLastNameBox.Focus();
            }
        }
    }
}
