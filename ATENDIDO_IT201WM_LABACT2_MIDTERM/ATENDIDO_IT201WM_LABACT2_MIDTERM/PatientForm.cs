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
    public partial class PatientForm : Form
    {
        public PatientForm()
        {
            InitializeComponent();
            this.Text = "Patient Records";
        }

        private void btnSavePatient_Click(object sender, EventArgs e)
        {
            if (txtPatientName.Text == "" ||
                txtAge.Text == "" ||
                txtAddress.Text == "" ||
                txtDiagnosis.Text == "")
            {
                MessageBox.Show(
                    "Please complete all patient fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            MessageBox.Show(
                "Patient Record Saved Successfully!\n\n" +
                "Patient Name: " + txtPatientName.Text + "\n" +
                "Age: " + txtAge.Text + "\n" +
                "Address: " + txtAddress.Text + "\n" +
                "Diagnosis: " + txtDiagnosis.Text,

                "Save Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            int age;

            if (!int.TryParse(txtAge.Text, out age))
            {
                MessageBox.Show(
                    "Age must be a valid number.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                txtAge.Focus();
                return;
            }
        }

        private void PatientForm_Load(object sender, EventArgs e)
        {

        }
    }
}
