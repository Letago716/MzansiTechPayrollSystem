namespace MzansiTechPayrollSystem
{
    public partial class Form1 : Form
    {
        PayrollCalculator calculator = new PayrollCalculator();
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnCalculateNetPay_Click(object sender, EventArgs e)
        {
            if (lbl08.Text == "")
            {
                MessageBox.Show("Please enter contractor name.");
                return;
            }

            if (!double.TryParse(txtHoursWorked.Text, out double hoursWorked))
            {
                MessageBox.Show("Please enter a valid number for hours worked.");
                return;
            }

            if (!int.TryParse(txtDependents.Text, out int dependents))
            {
                MessageBox.Show("Please enter a valid number for dependents.");
                return;
            }

            if (hoursWorked < 0)
            {
                MessageBox.Show("Hours worked cannot be negative.");
                return;
            }
            if(dependents < 0)
            {
                MessageBox.Show("Dependents cannot be negative.");
                return;
            }

            if (dependents > 10)
            {
                MessageBox.Show("Dependents cannot be more than 10.");
                return;
            }

            double grossPay = calculator.CalculateGrossPay(hoursWorked);
            double uif = calculator.CalculateUIF(grossPay);
            double paye = calculator.CalculatePAYE(grossPay, dependents);
            double membership = calculator.CalculateMembershipFee(grossPay);
            double totalDeductions = calculator.CalculateTotalDeductions(uif, paye, membership);
            double netpay = calculator.CalculateNetPay(grossPay, totalDeductions);

            txtGrossPay.Text = "R " + grossPay.ToString("0.00");
            txtUIF.Text = "R " + uif.ToString("0.00");
            txtPAYE.Text = "R " + paye.ToString("0.00");
            txtMembership.Text = "R " + membership.ToString("0.00");
            txtTotalDeductions.Text = "R " + totalDeductions.ToString("0.00");
            txtNetPay.Text = "R " + netpay.ToString("0.00");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtContractorName.Clear();
            txtHoursWorked.Clear();
            txtDependents.Clear();

            txtGrossPay.Clear();
            txtUIF.Clear();
            txtPAYE.Clear();
            txtTotalDeductions.Clear();
            txtNetPay.Clear();

            lbl08.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
