using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mondragon_IT202WM_Lab2ACT
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBrowse_Click_Click(object sender, EventArgs e)
        {
            
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files(.jpg; *.jpeg; *.png)|.jpg; *.jpeg; *.png";
            if (open.ShowDialog() == DialogResult.OK)
            {
                 picStudent.Image = new Bitmap(open.FileName);
                 picStudent.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                double creditUnits = double.Parse(txtCreditUnits.Text);
                double labFee = double.Parse(txtLabFee.Text);
                double miscFee = double.Parse(txtTotalMiscFee.Text);
                double ciscoFee = double.Parse(txtCiscoFee.Text);
                double bookletFee = double.Parse(txtBookletFee.Text);

                double tuitionTotal = creditUnits * 500;
                double totalFees = tuitionTotal + labFee + miscFee + ciscoFee + bookletFee;

                txtTotalTuitionFee.Text = tuitionTotal.ToString("N2");
                txtGrandTotal.Text = totalFees.ToString("N2");

                IstNumber.Items.Add(txtCourseNumber.Text);
                IstCourseCode.Items.Add(txtCourseCode.Text);
                IstCourseDesc.Items.Add(txtCourseDesc.Text);
                IstUnitLec.Items.Add(txtUnitLec.Text);
                IstUnitLab.Items.Add(txtUnitLab.Text);
                IstCreditUnits.Items.Add(txtCreditUnits.Text);
                IstTime.Items.Add(txtTime.Text);
                IstDay.Items.Add(txtDay.Text);

                txtSummaryTuition.Text = txtTotalTuitionFee.Text;
                txtSummaryUnits.Text = creditUnits.ToString();
                txtSummaryGrandTotal.Text = txtGrandTotal.Text;

            }
            catch
            {
                MessageBox.Show("make sure all unit and fee boxes have numbers and use 0 if empty");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            txtStudentName.Clear();
            txtStudentNumber.Clear();
            txtYearLevel.Clear();
            txtScholar.Clear();
            cmbPrograms.SelectedIndex = -1;
            dtpDateEnrolled.Value = DateTime.Now;

            txtCourseNumber.Clear();
            txtCourseCode.Clear();
            txtCourseDesc.Clear();
            txtUnitLec.Clear();
            txtUnitLab.Clear();
            txtTime.Clear();
            txtDay.Clear();

            txtCreditUnits.Clear();
            txtTotalNumUnits.Clear();
            txtLabFee.Clear();
            txtTotalTuitionFee.Clear();
            txtTotalMiscFee.Clear();
            txtCiscoFee.Clear();
            txtBookletFee.Clear();
            txtGrandTotal.Clear();

            IstNumber.Items.Clear();
            IstCourseCode.Items.Clear();
            IstCourseDesc.Items.Clear();
            IstUnitLec.Items.Clear();
            IstUnitLab.Items.Clear();
            IstCreditUnits.Items.Clear();
            IstTime.Items.Clear();
            IstDay.Items.Clear();

            txtCompLabFee.Clear();
            txtCiscoLabBottom.Clear();
            txtBookletBottom.Clear();
            txtTotalOtherFees.Clear();

            txtSummaryTuition.Clear();
            txtSummaryUnits.Clear();
            txtSummaryGrandTotal.Clear();

            picStudent.Image = null;
        }
    }
}

