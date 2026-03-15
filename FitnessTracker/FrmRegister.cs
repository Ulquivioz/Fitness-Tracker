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

namespace TWPFitnessTracker
{
    public partial class FrmRegister : Form
    {
        public FrmRegister()
        {
            InitializeComponent();
            // Set the initial state of the password text box to hide the password
            txtPassword.PasswordChar = '•';
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Testing
            try
            {
                //Presence Check
                if (txtUserName.Text == "" || txtPassword.Text == "" || txtTargetCalories.Text == "")
                {
                    MessageBox.Show("Enter data", "info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }


                //Testing for username according to the rule
                string uname = txtUserName.Text;
                if (!Regex.IsMatch(uname, "[A-Z]") || !Regex.IsMatch(uname, "[a-z]") || !Regex.IsMatch(uname, "[0-9]"))
                {
                    MessageBox.Show("Username can only contain letters and numbers.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;

                }

                //Testing password according to the rule
                string password = txtPassword.Text;
                //Checking the password meet the criteria or not
                if (txtPassword.Text.Length < 12 || !Regex.IsMatch(txtPassword.Text, "[A-Z]") || !Regex.IsMatch(txtPassword.Text, "[a-z]") || !Regex.IsMatch(txtPassword.Text, "[0-9]") || txtPassword.Text.Length < 12)
                {
                    MessageBox.Show("Password must be at least 12 characters long with uppercase and lowercase letter and a digit", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                //Boundry Testing for Target Calorie
                float tarCal = float.Parse(txtTargetCalories.Text);

                if (tarCal < 200 || tarCal >= 10000)
                {
                    MessageBox.Show("Goal Calories must between 200 and 10000", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                int id;
                DatabaseClass dbClass = new DatabaseClass();
                id = dbClass.checkExistingUser(uname);

                if (id == 0)
                {
                    dbClass.CreateUser(uname, password, tarCal);
                    MessageBox.Show("Registration success");

                    id = dbClass.checkExistingUser(uname);
                    FitnessForm fitnessForm = new FitnessForm(id, uname);
                    fitnessForm.Show();
                }
                else
                {
                    MessageBox.Show("User already exist");
                }
            }catch (Exception ex) 
            {
                MessageBox.Show("Please enter correct format"); 
            }
        }
        // Show Password
        private void ShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (ShowPassword.Checked || ShowPassword.Text == "Show")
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
