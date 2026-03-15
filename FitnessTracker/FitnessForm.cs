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
    public partial class FitnessForm : Form
    {
        int uid;
        string uname;
        public FitnessForm(int uid, String uname) // constructor function
        {
            InitializeComponent();
            this.uid = uid;
            this.uname = uname;
        }

        private void FitnessForm_Load(object sender, EventArgs e)
        {
            lblUser1.Text += uname;
        }

        private void rdoWalking_CheckedChanged(object sender, EventArgs e)
        {
            var choices = new Dictionary<string, string>();
            choices["2.8"] = "Light= 2.8";
            choices["3.5"] = "Moderate = 3.5";
            choices["5.0"] = "Fast = 5.0";
            cboMET.DataSource = new BindingSource(choices, null);
            cboMET.DisplayMember = "Value";
            cboMET.ValueMember = "Key";
        }

        private void rdoSwimming_CheckedChanged(object sender, EventArgs e)
        {
            var choices = new Dictionary<string, string>();
            choices["6.0"] = "Leisurely swimming = 4.8";
            choices["5.8"] = "moderate effort =6.0";
            choices["9.8"] = "freestyle, fast=9.8";
            cboMET.DataSource = new BindingSource(choices, null);
            cboMET.DisplayMember = "Value";
            cboMET.ValueMember = "Key";
        }

        private void rdoRunning_CheckedChanged(object sender, EventArgs e)
        {
            var choices = new Dictionary<string, string>();
            choices["8.3"] = "Slow Running = 8.3";
            choices["9.8"] = "moderate Running = 9.8";
            choices["11.0"] = "fast Running = 11.0";
            cboMET.DataSource = new BindingSource(choices, null);
            cboMET.DisplayMember = "Value";
            cboMET.ValueMember = "Key";
        }

        private void rdoCycling_CheckedChanged(object sender, EventArgs e)
        {
            var choices = new Dictionary<string, string>();
            choices["4.0"] = "Leisurely cycling = 4.0";
            choices["6.8"] = "Moderate cycling =6.8";
            choices["8.0"] = "Vigorous cycling =8.0";
            cboMET.DataSource = new BindingSource(choices, null);
            cboMET.DisplayMember = "Value";
            cboMET.ValueMember = "Key";
        }

        private void rdoJumpRope_CheckedChanged(object sender, EventArgs e)
        {
            var choices = new Dictionary<string, string>();
            choices["8.8"] = "Slow pace = 8.8";
            choices["11.8"] = "Moderate pace =11.8";
            choices["12.3"] = "Fast pace =12.3";
            cboMET.DataSource = new BindingSource(choices, null);
            cboMET.DisplayMember = "Value";
            cboMET.ValueMember = "Key";
        }

        private void rdoBoxing_CheckedChanged(object sender, EventArgs e)
        {
            var choices = new Dictionary<string, string>();
            choices["5.5"] = "Boxing (punching bag) = 5.5";
            choices["7.8"] = "Boxing (sparring) = 7.8";
            choices["12.8"] = "Boxing (competition) = 12.8 ";
            cboMET.DataSource = new BindingSource(choices, null);
            cboMET.DisplayMember = "Value";
            cboMET.ValueMember = "Key";
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            float curCal = 0f;
            float totalCal = 0f;
            float remainCal = 0f;
            float tarCal = 0f;

            //presence check
            if(txtWeight.Text == "" || txtTime.Text == "") {
                MessageBox.Show("Pleaese Enter data", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return ;
            }

            float weight = float.Parse(txtWeight.Text);
            float time = float.Parse(txtTime.Text);

            // range check for weight
            if (weight < 40 || weight > 200)
            {
                MessageBox.Show("Weight must be between 40 and 200", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // range check for time
            if (time < 1 || time > 10)
            {
                MessageBox.Show("Time must be between 1 and 10 hours", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            float MET = float.Parse(cboMET.SelectedValue.ToString());
            int aid = 0;

            if (rdoWalking.Checked)
            {
                WalkingClass walc = new WalkingClass();
                curCal = walc.CalculateWalking(weight, time, MET);
                aid = 1;
            }
            else if (rdoSwimming.Checked)
            {
                SwimmingClass swc = new SwimmingClass();
                curCal = swc.CalculateSwimming(weight, time, MET);
                aid = 2;
            }
            else if (rdoRunning.Checked)
            {
                RunningClass ruc = new RunningClass();
                curCal = ruc.CalculateRunning(weight, time, MET);
                aid = 3;    
            }
            else if (rdoCycling.Checked)
            {
                CyclingClass cyc = new CyclingClass();
                curCal = cyc.CalculateCycling(weight, time, MET);
                aid = 4;
            }
            else if (rdoJumpRope.Checked)
            {
                JumpRopeClass jpc = new JumpRopeClass();
                curCal = jpc.CalculateJumpRope(weight, time, MET);
                aid = 5;    
            }
            else if (rdoBoxing.Checked)
            {
                BoxingClass boc = new BoxingClass();
                curCal = boc.CalculateBoxing(weight, time, MET);
                aid = 6;
            }
            lblCalories.Text = "Calorie Burn" + curCal.ToString();
            DatabaseClass database = new DatabaseClass();

            database.insertCalvalue(uid,aid,weight,time,MET,curCal);

            tarCal = database.getTotalCal(uid);
            totalCal = database.getTotalCal(uid);
            // to show total calorie
            lblTotalCal.Text = "Total Calorie" + totalCal.ToString();

            remainCal = tarCal - totalCal;
            if (remainCal <= 0)
            {
                MessageBox.Show("Congrats!!!!You reached target!");
            }
        }
    }
}
