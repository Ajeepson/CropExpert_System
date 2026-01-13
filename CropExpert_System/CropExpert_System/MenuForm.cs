using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CropExpert_System
{
    public partial class MenuForm : Form
    {
        public MenuForm()
        {
            InitializeComponent();
        }

        private void MenuForm_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenDiagnosisForm("Maize");
        }
        private void OpenDiagnosisForm(string crop)
        {
            DiagnosisForm diag = new DiagnosisForm(crop);
            diag.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DiagnosisForm diag = new DiagnosisForm("Groundnut");
            diag.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DiagnosisForm diag = new DiagnosisForm("Millet");
            diag.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DiagnosisForm diag = new DiagnosisForm("Sourghum");
            diag.Show();
            this.Hide();
        }
    }
}
