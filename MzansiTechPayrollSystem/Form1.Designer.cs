namespace MzansiTechPayrollSystem
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbl08 = new Label();
            lbl09 = new Label();
            lbl10 = new Label();
            txtContractorName = new TextBox();
            txtHoursWorked = new TextBox();
            txtDependents = new TextBox();
            btnCalculateNetPay = new Button();
            btnReset = new Button();
            btnExit = new Button();
            label4 = new Label();
            lbl1 = new Label();
            lbl02 = new Label();
            lbl03 = new Label();
            lbl06 = new Label();
            lbl04 = new Label();
            lbl07 = new Label();
            txtGrossPay = new TextBox();
            txtPAYE = new TextBox();
            txtUIF = new TextBox();
            txtMembership = new TextBox();
            txtTotalDeductions = new TextBox();
            txtNetPay = new TextBox();
            SuspendLayout();
            // 
            // lbl08
            // 
            lbl08.AutoSize = true;
            lbl08.ForeColor = SystemColors.ButtonHighlight;
            lbl08.Location = new Point(87, 81);
            lbl08.Name = "lbl08";
            lbl08.Size = new Size(123, 20);
            lbl08.TabIndex = 0;
            lbl08.Text = "Contractor Name";
            lbl08.Click += label1_Click;
            // 
            // lbl09
            // 
            lbl09.AutoSize = true;
            lbl09.ForeColor = SystemColors.ButtonHighlight;
            lbl09.Location = new Point(107, 131);
            lbl09.Name = "lbl09";
            lbl09.Size = new Size(103, 20);
            lbl09.TabIndex = 1;
            lbl09.Text = "Hours Worked";
            // 
            // lbl10
            // 
            lbl10.AutoSize = true;
            lbl10.ForeColor = SystemColors.ButtonHighlight;
            lbl10.Location = new Point(45, 186);
            lbl10.Name = "lbl10";
            lbl10.Size = new Size(165, 20);
            lbl10.TabIndex = 2;
            lbl10.Text = "Number of Dependents";
            lbl10.Click += label3_Click;
            // 
            // txtContractorName
            // 
            txtContractorName.Location = new Point(240, 78);
            txtContractorName.Name = "txtContractorName";
            txtContractorName.Size = new Size(253, 27);
            txtContractorName.TabIndex = 3;
            // 
            // txtHoursWorked
            // 
            txtHoursWorked.Location = new Point(240, 131);
            txtHoursWorked.Name = "txtHoursWorked";
            txtHoursWorked.Size = new Size(253, 27);
            txtHoursWorked.TabIndex = 4;
            // 
            // txtDependents
            // 
            txtDependents.Location = new Point(240, 179);
            txtDependents.Name = "txtDependents";
            txtDependents.Size = new Size(253, 27);
            txtDependents.TabIndex = 5;
            // 
            // btnCalculateNetPay
            // 
            btnCalculateNetPay.Location = new Point(31, 272);
            btnCalculateNetPay.Name = "btnCalculateNetPay";
            btnCalculateNetPay.Size = new Size(135, 56);
            btnCalculateNetPay.TabIndex = 6;
            btnCalculateNetPay.Text = "Calculate Net Pay";
            btnCalculateNetPay.UseVisualStyleBackColor = true;
            btnCalculateNetPay.Click += btnCalculateNetPay_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(195, 272);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(135, 56);
            btnReset.TabIndex = 7;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(358, 272);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(135, 56);
            btnExit.TabIndex = 8;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(219, 19);
            label4.Name = "label4";
            label4.Size = new Size(409, 46);
            label4.TabIndex = 9;
            label4.Text = "Mzansi Tech Contractors";
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.ForeColor = SystemColors.ButtonHighlight;
            lbl1.Location = new Point(712, 85);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(74, 20);
            lbl1.TabIndex = 10;
            lbl1.Text = "Gross Pay:";
            // 
            // lbl02
            // 
            lbl02.AutoSize = true;
            lbl02.ForeColor = SystemColors.ButtonHighlight;
            lbl02.Location = new Point(672, 122);
            lbl02.Name = "lbl02";
            lbl02.Size = new Size(114, 20);
            lbl02.TabIndex = 11;
            lbl02.Text = "PAYE Deduction";
            // 
            // lbl03
            // 
            lbl03.AutoSize = true;
            lbl03.ForeColor = SystemColors.ButtonHighlight;
            lbl03.Location = new Point(672, 168);
            lbl03.Name = "lbl03";
            lbl03.Size = new Size(103, 20);
            lbl03.TabIndex = 12;
            lbl03.Text = "UIF Deduction";
            // 
            // lbl06
            // 
            lbl06.AutoSize = true;
            lbl06.ForeColor = SystemColors.ButtonHighlight;
            lbl06.Location = new Point(672, 263);
            lbl06.Name = "lbl06";
            lbl06.Size = new Size(124, 20);
            lbl06.TabIndex = 13;
            lbl06.Text = "Total Deductions:";
            // 
            // lbl04
            // 
            lbl04.AutoSize = true;
            lbl04.ForeColor = SystemColors.ButtonHighlight;
            lbl04.Location = new Point(672, 213);
            lbl04.Name = "lbl04";
            lbl04.Size = new Size(122, 20);
            lbl04.TabIndex = 14;
            lbl04.Text = "Membership Fee:";
            lbl04.Click += label9_Click;
            // 
            // lbl07
            // 
            lbl07.AutoSize = true;
            lbl07.ForeColor = SystemColors.ButtonHighlight;
            lbl07.Location = new Point(717, 318);
            lbl07.Name = "lbl07";
            lbl07.Size = new Size(62, 20);
            lbl07.TabIndex = 15;
            lbl07.Text = "Net Pay:";
            // 
            // txtGrossPay
            // 
            txtGrossPay.Location = new Point(814, 78);
            txtGrossPay.Name = "txtGrossPay";
            txtGrossPay.Size = new Size(253, 27);
            txtGrossPay.TabIndex = 16;
            // 
            // txtPAYE
            // 
            txtPAYE.Location = new Point(814, 115);
            txtPAYE.Name = "txtPAYE";
            txtPAYE.Size = new Size(253, 27);
            txtPAYE.TabIndex = 17;
            // 
            // txtUIF
            // 
            txtUIF.Location = new Point(814, 161);
            txtUIF.Name = "txtUIF";
            txtUIF.Size = new Size(253, 27);
            txtUIF.TabIndex = 18;
            // 
            // txtMembership
            // 
            txtMembership.Location = new Point(814, 206);
            txtMembership.Name = "txtMembership";
            txtMembership.Size = new Size(253, 27);
            txtMembership.TabIndex = 19;
            // 
            // txtTotalDeductions
            // 
            txtTotalDeductions.Location = new Point(814, 256);
            txtTotalDeductions.Name = "txtTotalDeductions";
            txtTotalDeductions.Size = new Size(253, 27);
            txtTotalDeductions.TabIndex = 20;
            // 
            // txtNetPay
            // 
            txtNetPay.Location = new Point(814, 311);
            txtNetPay.Name = "txtNetPay";
            txtNetPay.Size = new Size(253, 27);
            txtNetPay.TabIndex = 21;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(1142, 450);
            Controls.Add(txtNetPay);
            Controls.Add(txtTotalDeductions);
            Controls.Add(txtMembership);
            Controls.Add(txtUIF);
            Controls.Add(txtPAYE);
            Controls.Add(txtGrossPay);
            Controls.Add(lbl07);
            Controls.Add(lbl04);
            Controls.Add(lbl06);
            Controls.Add(lbl03);
            Controls.Add(lbl02);
            Controls.Add(lbl1);
            Controls.Add(label4);
            Controls.Add(btnExit);
            Controls.Add(btnReset);
            Controls.Add(btnCalculateNetPay);
            Controls.Add(txtDependents);
            Controls.Add(txtHoursWorked);
            Controls.Add(txtContractorName);
            Controls.Add(lbl10);
            Controls.Add(lbl09);
            Controls.Add(lbl08);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl08;
        private Label lbl09;
        private Label lbl10;
        private TextBox txtContractorName;
        private TextBox txtHoursWorked;
        private TextBox txtDependents;
        private Button btnCalculateNetPay;
        private Button btnReset;
        private Button btnExit;
        private Label label4;
        private Label lbl1;
        private Label lbl02;
        private Label lbl03;
        private Label lbl06;
        private Label lbl04;
        private Label lbl07;
        private TextBox txtGrossPay;
        private TextBox txtPAYE;
        private TextBox txtUIF;
        private TextBox txtMembership;
        private TextBox txtTotalDeductions;
        private TextBox txtNetPay;
    }
}
