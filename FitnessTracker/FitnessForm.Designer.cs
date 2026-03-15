namespace TWPFitnessTracker
{
    partial class FitnessForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FitnessForm));
            this.lblUser = new System.Windows.Forms.Label();
            this.rdoBoxing = new System.Windows.Forms.RadioButton();
            this.rdoJumpRope = new System.Windows.Forms.RadioButton();
            this.rdoCycling = new System.Windows.Forms.RadioButton();
            this.rdoRunning = new System.Windows.Forms.RadioButton();
            this.rdoSwimming = new System.Windows.Forms.RadioButton();
            this.rdoWalking = new System.Windows.Forms.RadioButton();
            this.lblUser1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtWeight = new System.Windows.Forms.TextBox();
            this.txtTime = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.cboMET = new System.Windows.Forms.ComboBox();
            this.lblCalories = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.lblTotalCal = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUser.Location = new System.Drawing.Point(12, 9);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(0, 28);
            this.lblUser.TabIndex = 0;
            // 
            // rdoBoxing
            // 
            this.rdoBoxing.AutoSize = true;
            this.rdoBoxing.BackColor = System.Drawing.Color.Transparent;
            this.rdoBoxing.ForeColor = System.Drawing.Color.Yellow;
            this.rdoBoxing.Location = new System.Drawing.Point(510, 136);
            this.rdoBoxing.Name = "rdoBoxing";
            this.rdoBoxing.Size = new System.Drawing.Size(69, 20);
            this.rdoBoxing.TabIndex = 5;
            this.rdoBoxing.TabStop = true;
            this.rdoBoxing.Text = "Boxing";
            this.rdoBoxing.UseVisualStyleBackColor = false;
            this.rdoBoxing.CheckedChanged += new System.EventHandler(this.rdoBoxing_CheckedChanged);
            // 
            // rdoJumpRope
            // 
            this.rdoJumpRope.AutoSize = true;
            this.rdoJumpRope.BackColor = System.Drawing.Color.Transparent;
            this.rdoJumpRope.ForeColor = System.Drawing.Color.Yellow;
            this.rdoJumpRope.Location = new System.Drawing.Point(261, 136);
            this.rdoJumpRope.Name = "rdoJumpRope";
            this.rdoJumpRope.Size = new System.Drawing.Size(98, 20);
            this.rdoJumpRope.TabIndex = 4;
            this.rdoJumpRope.TabStop = true;
            this.rdoJumpRope.Text = "Jump Rope";
            this.rdoJumpRope.UseVisualStyleBackColor = false;
            this.rdoJumpRope.CheckedChanged += new System.EventHandler(this.rdoJumpRope_CheckedChanged);
            // 
            // rdoCycling
            // 
            this.rdoCycling.AutoSize = true;
            this.rdoCycling.BackColor = System.Drawing.Color.Transparent;
            this.rdoCycling.ForeColor = System.Drawing.Color.Yellow;
            this.rdoCycling.Location = new System.Drawing.Point(28, 136);
            this.rdoCycling.Name = "rdoCycling";
            this.rdoCycling.Size = new System.Drawing.Size(72, 20);
            this.rdoCycling.TabIndex = 3;
            this.rdoCycling.TabStop = true;
            this.rdoCycling.Text = "Cycling";
            this.rdoCycling.UseVisualStyleBackColor = false;
            this.rdoCycling.CheckedChanged += new System.EventHandler(this.rdoCycling_CheckedChanged);
            // 
            // rdoRunning
            // 
            this.rdoRunning.AutoSize = true;
            this.rdoRunning.BackColor = System.Drawing.Color.Transparent;
            this.rdoRunning.ForeColor = System.Drawing.Color.Yellow;
            this.rdoRunning.Location = new System.Drawing.Point(510, 43);
            this.rdoRunning.Name = "rdoRunning";
            this.rdoRunning.Size = new System.Drawing.Size(77, 20);
            this.rdoRunning.TabIndex = 2;
            this.rdoRunning.TabStop = true;
            this.rdoRunning.Text = "Running";
            this.rdoRunning.UseVisualStyleBackColor = false;
            this.rdoRunning.CheckedChanged += new System.EventHandler(this.rdoRunning_CheckedChanged);
            // 
            // rdoSwimming
            // 
            this.rdoSwimming.AutoSize = true;
            this.rdoSwimming.BackColor = System.Drawing.Color.Transparent;
            this.rdoSwimming.ForeColor = System.Drawing.Color.Yellow;
            this.rdoSwimming.Location = new System.Drawing.Point(261, 43);
            this.rdoSwimming.Name = "rdoSwimming";
            this.rdoSwimming.Size = new System.Drawing.Size(89, 20);
            this.rdoSwimming.TabIndex = 1;
            this.rdoSwimming.TabStop = true;
            this.rdoSwimming.Text = "Swimming";
            this.rdoSwimming.UseVisualStyleBackColor = false;
            this.rdoSwimming.CheckedChanged += new System.EventHandler(this.rdoSwimming_CheckedChanged);
            // 
            // rdoWalking
            // 
            this.rdoWalking.AutoSize = true;
            this.rdoWalking.BackColor = System.Drawing.Color.Transparent;
            this.rdoWalking.ForeColor = System.Drawing.Color.Yellow;
            this.rdoWalking.Location = new System.Drawing.Point(28, 43);
            this.rdoWalking.Name = "rdoWalking";
            this.rdoWalking.Size = new System.Drawing.Size(77, 20);
            this.rdoWalking.TabIndex = 0;
            this.rdoWalking.TabStop = true;
            this.rdoWalking.Text = "Walking";
            this.rdoWalking.UseVisualStyleBackColor = false;
            this.rdoWalking.CheckedChanged += new System.EventHandler(this.rdoWalking_CheckedChanged);
            // 
            // lblUser1
            // 
            this.lblUser1.AutoSize = true;
            this.lblUser1.BackColor = System.Drawing.Color.Transparent;
            this.lblUser1.Font = new System.Drawing.Font("MS Reference Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUser1.ForeColor = System.Drawing.Color.Yellow;
            this.lblUser1.Location = new System.Drawing.Point(36, 20);
            this.lblUser1.Name = "lblUser1";
            this.lblUser1.Size = new System.Drawing.Size(118, 26);
            this.lblUser1.TabIndex = 12;
            this.lblUser1.Text = "Welcome ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Yellow;
            this.label2.Location = new System.Drawing.Point(102, 283);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 19);
            this.label2.TabIndex = 13;
            this.label2.Text = "Weight";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Yellow;
            this.label3.Location = new System.Drawing.Point(102, 340);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 19);
            this.label3.TabIndex = 14;
            this.label3.Text = "Time";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Yellow;
            this.label4.Location = new System.Drawing.Point(102, 391);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 19);
            this.label4.TabIndex = 15;
            this.label4.Text = "MET";
            // 
            // txtWeight
            // 
            this.txtWeight.Location = new System.Drawing.Point(204, 280);
            this.txtWeight.Multiline = true;
            this.txtWeight.Name = "txtWeight";
            this.txtWeight.Size = new System.Drawing.Size(201, 34);
            this.txtWeight.TabIndex = 16;
            // 
            // txtTime
            // 
            this.txtTime.Location = new System.Drawing.Point(204, 337);
            this.txtTime.Multiline = true;
            this.txtTime.Name = "txtTime";
            this.txtTime.Size = new System.Drawing.Size(201, 34);
            this.txtTime.TabIndex = 17;
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.Yellow;
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnCalculate.Location = new System.Drawing.Point(470, 381);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(108, 34);
            this.btnCalculate.TabIndex = 19;
            this.btnCalculate.Text = "Calculate";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // cboMET
            // 
            this.cboMET.FormattingEnabled = true;
            this.cboMET.Location = new System.Drawing.Point(204, 391);
            this.cboMET.Name = "cboMET";
            this.cboMET.Size = new System.Drawing.Size(201, 24);
            this.cboMET.TabIndex = 21;
            // 
            // lblCalories
            // 
            this.lblCalories.AutoSize = true;
            this.lblCalories.BackColor = System.Drawing.Color.Transparent;
            this.lblCalories.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblCalories.Location = new System.Drawing.Point(616, 390);
            this.lblCalories.Name = "lblCalories";
            this.lblCalories.Size = new System.Drawing.Size(64, 16);
            this.lblCalories.TabIndex = 22;
            this.lblCalories.Text = "Calories=";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.rdoBoxing);
            this.groupBox1.Controls.Add(this.rdoRunning);
            this.groupBox1.Controls.Add(this.rdoCycling);
            this.groupBox1.Controls.Add(this.rdoWalking);
            this.groupBox1.Controls.Add(this.rdoJumpRope);
            this.groupBox1.Controls.Add(this.rdoSwimming);
            this.groupBox1.ForeColor = System.Drawing.Color.Yellow;
            this.groupBox1.Location = new System.Drawing.Point(93, 64);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(620, 189);
            this.groupBox1.TabIndex = 23;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Choose an Activity";
            // 
            // lblTotalCal
            // 
            this.lblTotalCal.AutoSize = true;
            this.lblTotalCal.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalCal.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblTotalCal.Location = new System.Drawing.Point(467, 319);
            this.lblTotalCal.Name = "lblTotalCal";
            this.lblTotalCal.Size = new System.Drawing.Size(38, 16);
            this.lblTotalCal.TabIndex = 24;
            this.lblTotalCal.Text = "Total";
            // 
            // FitnessForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(814, 450);
            this.Controls.Add(this.lblTotalCal);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblCalories);
            this.Controls.Add(this.cboMET);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.txtTime);
            this.Controls.Add(this.txtWeight);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblUser1);
            this.Controls.Add(this.lblUser);
            this.DoubleBuffered = true;
            this.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Name = "FitnessForm";
            this.Text = "FitnessForm";
            this.Load += new System.EventHandler(this.FitnessForm_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.RadioButton rdoBoxing;
        private System.Windows.Forms.RadioButton rdoJumpRope;
        private System.Windows.Forms.RadioButton rdoCycling;
        private System.Windows.Forms.RadioButton rdoRunning;
        private System.Windows.Forms.RadioButton rdoSwimming;
        private System.Windows.Forms.RadioButton rdoWalking;
        private System.Windows.Forms.Label lblUser1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtWeight;
        private System.Windows.Forms.TextBox txtTime;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.ComboBox cboMET;
        private System.Windows.Forms.Label lblCalories;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label lblTotalCal;
    }
}