using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TWPFitnessTracker
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
            // Set the initial state of the password text box to hide the password
            txtPassword.PasswordChar = '•';
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            //presence check
            if (string.IsNullOrEmpty(txtUserName.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Please enter all data");
                return;
            }

            string uname = txtUserName.Text;
            string password = txtPassword.Text;

            DatabaseClass databaseClass = new DatabaseClass();
            int id = databaseClass.Login(uname, password);

            if (id == 0) {
                MessageBox.Show("Login failure");
            }
            else
            {
                MessageBox.Show("Login Success");
                FitnessForm fitnessForm = new FitnessForm(id, uname);
                fitnessForm.ShowDialog();
            }

            
            // range check
            if (txtPassword.Text.Length <= 5)
            {
                MessageBox.Show("Password length mustn't be less than 6");

            }
            else if (txtPassword.Text.Length >= 12)
            {
                MessageBox.Show("Please length mustn't be more than 12");
                return;
            }
        }

        private void ShowPassword_CheckedChanged_1(object sender, EventArgs e)
        {
            if (ShowPassword.Checked || ShowPassword.Text=="Show")
            {
                txtPassword.PasswordChar = '\0';

            }
            else
            {
                txtPassword.PasswordChar = '•';
            }

        }
    }
}
