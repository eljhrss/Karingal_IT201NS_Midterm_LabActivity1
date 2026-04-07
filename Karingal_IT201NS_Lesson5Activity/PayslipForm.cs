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
    public partial class PayslipForm : Form
    {
        public PayslipForm(string payslipText)
        {
            InitializeComponent();

            txtPayslip.Font = new System.Drawing.Font("Courier New", 10);
            txtPayslip.Multiline = true;
            txtPayslip.ReadOnly = true;
            txtPayslip.ScrollBars = ScrollBars.Vertical;

            txtPayslip.Text = payslipText;
        }
        private void PayslipForm_Load(object sender, EventArgs e)
        {

        }
    }
}
