using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATENDIDO_IT201WM_LABACT2_MIDTERM
{
    public partial class BillingForm : Form
    {
        public BillingForm()
        {
            InitializeComponent();
            this.Text = "Billing System";
        }

        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            string name = txtBillPatientName.Text;
            string amount = txtAmount.Text;
            string status = cmbStatus.Text;

            MessageBox.Show(
                "Billing Processed:\n\n" +
                "Patient: " + name + "\n" +
                "Amount: " + amount + "\n" +
                "Status: " + status,
                "Success"
            );
        }

        private void BillingForm_Load(object sender, EventArgs e)
        {

        }
    }
}
