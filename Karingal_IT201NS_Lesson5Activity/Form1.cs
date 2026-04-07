using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Karingal_IT201NS_Lesson5Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private decimal ComputeSSS(decimal grossIncome)
        {
            if (grossIncome <= 3250) return 135;
            else if (grossIncome <= 3750) return 157.50m;
            else if (grossIncome <= 4250) return 180;
            else if (grossIncome <= 4750) return 202.50m;
            else if (grossIncome <= 5250) return 225;
            else if (grossIncome <= 5750) return 247.50m;
            else if (grossIncome <= 6250) return 270;
            else if (grossIncome <= 6750) return 292.50m;
            else if (grossIncome <= 7250) return 315;
            else if (grossIncome <= 7750) return 337.50m;
            else if (grossIncome <= 8250) return 360;
            else if (grossIncome <= 8750) return 382.50m;
            else if (grossIncome <= 9250) return 405;
            else if (grossIncome <= 9750) return 427.50m;
            else if (grossIncome <= 10250) return 450;
            else if (grossIncome <= 10750) return 472.50m;
            else if (grossIncome <= 11250) return 495;
            else if (grossIncome <= 11750) return 517.50m;
            else if (grossIncome <= 12250) return 540;
            else if (grossIncome <= 12750) return 562.50m;
            else if (grossIncome <= 13250) return 585;
            else if (grossIncome <= 13750) return 607.50m;
            else if (grossIncome <= 14250) return 630;
            else if (grossIncome <= 14750) return 652.50m;
            else if (grossIncome <= 15250) return 675;
            else if (grossIncome <= 15750) return 697.50m;
            else if (grossIncome <= 16250) return 720;
            else if (grossIncome <= 16750) return 742.50m;
            else if (grossIncome <= 17250) return 765;
            else if (grossIncome <= 17750) return 787.50m;
            else if (grossIncome <= 18250) return 810;
            else if (grossIncome <= 18750) return 832.50m;
            else if (grossIncome <= 19250) return 855;
            else if (grossIncome <= 19750) return 877.50m;
            else return 900; // max contribution
        }

        private decimal ComputePhilHealth(decimal grossIncome)
        {
            return (grossIncome * 0.05m) / 2;
        }

        private decimal ComputeTax(decimal grossIncome)
        {
            if (grossIncome <= 20833) return 0;
            else if (grossIncome <= 33333) return (grossIncome - 20833) * 0.20m;
            else if (grossIncome <= 66667) return (grossIncome - 33333) * 0.25m + 2500;
            else if (grossIncome <= 166667) return (grossIncome - 66667) * 0.30m + 10833;
            else if (grossIncome <= 666667) return (grossIncome - 166667) * 0.32m + 40833;
            else return (grossIncome - 666667) * 0.35m + 200833;
        }

        private void lblRatePerHour1_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnGrossIncome_Click(object sender, EventArgs e)
        {
            decimal basicRate = decimal.Parse(txtRatePerHour1.Text);
            decimal basicHours = decimal.Parse(txtNumberOfHours1.Text);
            decimal honorRate = decimal.Parse(txtRatePerHour2.Text);
            decimal honorHours = decimal.Parse(txtNumberOfHours2.Text);
            decimal otherRate = decimal.Parse(txtRatePerHour3.Text);
            decimal otherHours = decimal.Parse(txtNumberOfHours3.Text);

            decimal basicIncome = basicRate * basicHours;
            decimal honorIncome = honorRate * honorHours;
            decimal otherIncome = otherRate * otherHours;

            txtIncome1.Text = basicIncome.ToString("N2");
            txtIncome2.Text = honorIncome.ToString("N2");
            txtIncome3.Text = otherIncome.ToString("N2");

            decimal grossIncome = basicIncome + honorIncome + otherIncome;
            txtGrossIncome.Text = grossIncome.ToString("N2");

            decimal pagibig = 200m;
            decimal sss = ComputeSSS(grossIncome);
            decimal philhealth = ComputePhilHealth(grossIncome);
            decimal tax = ComputeTax(grossIncome);

            txtSSSContribution.Text = sss.ToString("N2");
            txtPhilhealthContribution.Text = philhealth.ToString("N2");
            txtPagibigContribution.Text = pagibig.ToString("N2");
            txtIncomeTaxContribution.Text = tax.ToString("N2");
        }

        private void btnNetIncome_Click(object sender, EventArgs e)
        {
            decimal SafeParse(TextBox txt)
            {
                decimal value;
                if (decimal.TryParse(txt.Text, out value))
                {
                    return value;
                }
                return 0; 
            }

            decimal grossIncome = SafeParse(txtGrossIncome);

            decimal sss = SafeParse(txtSSSContribution);
            decimal philhealth = SafeParse(txtPhilhealthContribution);
            decimal pagibig = SafeParse(txtPagibigContribution);
            decimal tax = SafeParse(txtIncomeTaxContribution);

            decimal sssLoan = SafeParse(txtSSSLoan);
            decimal pagibigLoan = SafeParse(txtPagibigLoan);
            decimal facultySavingsDeposit = SafeParse(txtFacultySavingsDeposit);
            decimal facultySavingsLoan = SafeParse(txtFacultySavingsLoan);
            decimal salaryLoan = SafeParse(txtSalaryLoan);
            decimal otherLoan = SafeParse(txtOtherLoan);

            decimal totalDeductions = sss + philhealth + pagibig + tax +
                                      sssLoan + pagibigLoan +
                                      facultySavingsDeposit + facultySavingsLoan +
                                      salaryLoan + otherLoan;

            txtTotalDeductions.Text = totalDeductions.ToString("N2");

            decimal netIncome = grossIncome - totalDeductions;

            txtNetIncome.Text = netIncome.ToString("N2");
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox)
                {
                    ((TextBox)c).Clear();
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            btnGrossIncome_Click(sender, e);
            btnNetIncome_Click(sender, e);

            MessageBox.Show("Employee payroll record updated successfully!", "Update");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string payslip =
        "================= PAYSLIP REPORT =================" + Environment.NewLine +
        "Employee Name:   " + txtFirstname.Text + " " + txtSurname.Text + Environment.NewLine +
        "Department:      " + txtDepartment.Text + Environment.NewLine +
        "Employee Number: " + txtEmployeeNumber.Text + Environment.NewLine +
        "Paydate:         " + txtPaydate.Text + Environment.NewLine +
        "--------------------------------------------------" + Environment.NewLine +
        "Basic Income:        " + txtIncome1.Text + Environment.NewLine +
        "Honorarium Income:   " + txtIncome2.Text + Environment.NewLine +
        "Other Income:        " + txtIncome3.Text + Environment.NewLine +
        "Gross Income:        " + txtGrossIncome.Text + Environment.NewLine +
        "--------------------------------------------------" + Environment.NewLine +
        "SSS Contribution:    " + txtSSSContribution.Text + Environment.NewLine +
        "PhilHealth:          " + txtPhilhealthContribution.Text + Environment.NewLine +
        "Pagibig:             " + txtPagibigContribution.Text + Environment.NewLine +
        "Income Tax:          " + txtIncomeTaxContribution.Text + Environment.NewLine +
        "--------------------------------------------------" + Environment.NewLine +
        "Total Deductions:    " + txtTotalDeductions.Text + Environment.NewLine +
        "NET INCOME:          " + txtNetIncome.Text + Environment.NewLine +
        "==================================================";

            PayslipForm payslipForm = new PayslipForm(payslip);
            payslipForm.ShowDialog();
        }
    }
}
