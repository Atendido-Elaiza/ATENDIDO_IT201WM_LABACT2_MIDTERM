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
    public partial class HospitalDashboard : Form
    {
        public HospitalDashboard()
        {
            InitializeComponent();
        }

            private void patientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PatientForm frm = new PatientForm();
            frm.MdiParent = this; 
            frm.Show();
        }

        private void doctorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DoctorForm frm = new DoctorForm();
            frm.MdiParent = this;
            frm.Show();
        }

        private void billingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BillingForm frm = new BillingForm();
            frm.MdiParent = this;
            frm.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
