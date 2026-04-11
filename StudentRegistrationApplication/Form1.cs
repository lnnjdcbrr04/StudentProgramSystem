using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRegistrationApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void radFemale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] months = { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", " November", "December" };

            foreach (string m in months)
            {
                cmbMonth.Items.Add(m);
            }

            for (int i = 1; i <= 31; i++)
            {
                cmbDay.Items.Add(i);
            }

            for (int i = 1900; i <= 2026; i++)
            {
                cmbYear.Items.Add(i);
            }

            ArrayList programs = new ArrayList();

            programs.Add("Bachelor of Science in Computer Science");
            programs.Add("Bachelor of Science in Information Technology");
            programs.Add("Bachelor of Science in Information Systems");
            programs.Add("Bachelor of Science in Computer Engineering");

            foreach (string program in programs)
            {
                cmbProgram.Items.Add(program);
            }

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string lastName = txtLastname.Text;
            string firstName = txtFirstname.Text;
            string middleName = txtMiddlename.Text;

            string gender = "";

            if (radMale.Checked)
            {
                gender = "Male";
            }

            else if (radFemale.Checked) {
                {
                    gender = "Female";
                }

            string day = cmbDay.Text;
            string month = cmbMonth.Text;
            string year = cmbYear.Text;

            string program = cmbProgram.Text;

                ShowStudent(firstName, middleName, lastName);
                ShowStudent(firstName, middleName, lastName, gender);
                ShowStudent(firstName, middleName, lastName, gender, program);


            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.png;*.bmp";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
            }
        }

        public void ShowStudent(string firstName, string middleName, string lastName)
        {
            MessageBox.Show("Name: " + firstName + " " + middleName + " " + lastName);
        }

        public void ShowStudent(string firstName, string middleName, string lastName, string gender)
        {
            MessageBox.Show("Name: " + firstName + " " + middleName + " " + lastName + "\nGender: " + gender);
        }

        public void ShowStudent(string firstName, string middleName, string lastName, string gender, string program)
        {
            MessageBox.Show("Name: " + firstName + " " + middleName + " " + lastName + "\nGender: " + gender + "\nProgram: " + program);
        }
    }
}
