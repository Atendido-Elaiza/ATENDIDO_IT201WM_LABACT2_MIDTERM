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
    public partial class DoctorForm : Form
    {
        public DoctorForm()
        {
            InitializeComponent();
            this.Text = "Doctor Profiles";
        }

        private void btnSaveDoctor_Click(object sender, EventArgs e)
        {
            string name = txtDoctorName.Text;
            string specialization = txtSpecialization.Text;

            MessageBox.Show(
                "Doctor Saved:\n\n" +
                "Name: " + name + "\n" +
                "Specialization: " + specialization,
                "Success"
            );
        }
    }
}
