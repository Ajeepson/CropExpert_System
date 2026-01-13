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
    public partial class DiagnosisForm : Form
    {
        // Property to store the selected crop
        private string cropName;
        public DiagnosisForm(string crop)
        {
            InitializeComponent();
            cropName = crop;
            //this.cropName = cropName;
            lblCropName.Text = cropName + " Disease Diagnosis";
            lblCropName.Text = crop + " Disease Diagnosis";

            // Clear old items
            clbSymptoms.Items.Clear();

            // Load unique symptoms for selected crop
            if (KnowledgeBase.CropDiseases.ContainsKey(crop))
            {
                var cropDiseases = KnowledgeBase.CropDiseases[crop];
                var allSymptoms = cropDiseases.SelectMany(d => d.Symptoms).Distinct().ToList();
                foreach (var symptom in allSymptoms)
                {
                    clbSymptoms.Items.Add(symptom);
                }
            }

        }

        private void DiagnosisForm_Load(object sender, EventArgs e)
        {

        }

        private void lblCropName_Click(object sender, EventArgs e)
        {

        }

        private void btnDiagnose_Click(object sender, EventArgs e)
        {

            var selectedSymptoms = clbSymptoms.CheckedItems.Cast<string>().ToList();
            string crop = lblCropName.Text.Replace(" Disease Diagnosis", "");

            if (!KnowledgeBase.CropDiseases.ContainsKey(crop))
                return;

            var cropDiseases = KnowledgeBase.CropDiseases[crop];

            DiseaseInfo bestMatch = null;
            int maxMatch = 0;

            foreach (var disease in cropDiseases)
            {
                int matches = disease.Symptoms.Count(s => selectedSymptoms.Contains(s));
                if (matches > maxMatch)
                {
                    maxMatch = matches;
                    bestMatch = disease;
                }
            }

            if (bestMatch != null && maxMatch > 0)
            {
                // Show results
                lblDiseaseName.Text = "Disease Name: " + bestMatch.DiseaseName;
                txtCauses.Text = bestMatch.Causes;
                txtRecommendation.Text = bestMatch.Recommendation;
                txtPrecautions.Text = bestMatch.Precautions;

                if (File.Exists(bestMatch.ImagePath))
                {
                    pbDiseaseImage.Image = Image.FromFile(bestMatch.ImagePath);
                }
            }
            else
            {
                MessageBox.Show("No disease matches the selected symptoms.", "Diagnosis Result");
            }


        }

        private void button1_Click(object sender, EventArgs e)
        {
            for(int i = 0; i < clbSymptoms.Items.Count; i++)
        clbSymptoms.SetItemChecked(i, false);

            lblDiseaseName.Text = "Disease Name: ";
            txtCauses.Clear();
            txtRecommendation.Clear();
            txtPrecautions.Clear();
            pbDiseaseImage.Image = null;
        }
    }
}
