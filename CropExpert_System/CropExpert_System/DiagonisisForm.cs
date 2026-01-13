using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CropExpert_System
{
    public partial class DiagnosisForm : Form
    {
        // Property to store the selected crop
        private readonly string cropName;

        // Expert-system state
        private List<DiseaseInfo> candidates = new();
        private HashSet<string> askedSymptoms = new(StringComparer.OrdinalIgnoreCase);
        private HashSet<string> positiveSymptoms = new(StringComparer.OrdinalIgnoreCase);

        // Dynamic question controls (reuse designer lblQuestion; only create new buttons)
        private Button btnYes;
        private Button btnNo;
        private Button btnRestart;

        public DiagnosisForm(string crop)
        {
            InitializeComponent();

            cropName = crop ?? string.Empty;
            lblCropName.Text = cropName + " Disease Diagnosis";

            // Hide existing checklist (we no longer use it for input)
            if (clbSymptoms != null) clbSymptoms.Visible = false;

            // Initialize UI for Q&A (reuse designer lblQuestion)
            CreateQuestionControls();

            // Prepare candidates from knowledge base
            if (KnowledgeBase.CropDiseases.ContainsKey(cropName))
            {
                candidates = KnowledgeBase.CropDiseases[cropName].ToList();
            }
            else
            {
                candidates = new List<DiseaseInfo>();
            }

            // Set initial prompt
            lblQuestion.Text = "Click Diagnose to start the expert Q&A.";
            // Ensure the designer label layout fits our usage
            lblQuestion.AutoSize = false;
            lblQuestion.Size = new Size(380, 60);
            lblQuestion.Location = new Point(20, 20);
        }

        private void CreateQuestionControls()
        {
            // Configure the designer lblQuestion instead of creating a new one.
            lblQuestion.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblQuestion.TextAlign = ContentAlignment.MiddleLeft;

            // Yes button
            btnYes = new Button
            {
                Text = "Yes",
                Location = new Point(20, 100),
                Size = new Size(80, 30),
                Enabled = false
            };
            btnYes.Click += BtnYes_Click;
            // add to left panel so it appears in the same area as the question label
            panel2.Controls.Add(btnYes);

            // No button
            btnNo = new Button
            {
                Text = "No",
                Location = new Point(110, 100),
                Size = new Size(80, 30),
                Enabled = false
            };
            btnNo.Click += BtnNo_Click;
            panel2.Controls.Add(btnNo);

            // Restart button (separate from existing Reset)
            btnRestart = new Button
            {
                Text = "Restart Q&A",
                Location = new Point(200, 100),
                Size = new Size(110, 30),
                Enabled = true
            };
            btnRestart.Click += BtnRestart_Click;
            panel2.Controls.Add(btnRestart);
        }

        private void DiagnosisForm_Load(object sender, EventArgs e)
        {
        }

        private void lblCropName_Click(object sender, EventArgs e)
        {
        }

        // Entry: user clicks Diagnose -> begin Q&A flow
        private void btnDiagnose_Click(object sender, EventArgs e)
        {
            // Reset any previous state
            ResetExpertState();

            if (candidates == null || candidates.Count == 0)
            {
                MessageBox.Show("No disease data available for the selected crop.", "Diagnosis");
                return;
            }

            AskNextQuestion();
        }

        private void AskNextQuestion()
        {
            var nextSymptom = PickNextSymptom();
            if (nextSymptom == null)
            {
                ConcludeDiagnosisByBestMatch();
                return;
            }

            lblQuestion.Text = $"Does the crop show: \"{nextSymptom}\" ?";
            btnYes.Enabled = true;
            btnNo.Enabled = true;
        }

        private string PickNextSymptom()
        {
            var symptomCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var d in candidates)
            {
                if (d.Symptoms == null) continue;
                foreach (var s in d.Symptoms)
                {
                    if (string.IsNullOrWhiteSpace(s)) continue;
                    if (askedSymptoms.Contains(s)) continue;
                    symptomCounts.TryGetValue(s, out var count);
                    symptomCounts[s] = count + 1;
                }
            }

            if (symptomCounts.Count == 0) return null;

            var total = candidates.Count;
            var best = symptomCounts
                .Where(kv => kv.Value > 0 && kv.Value < total)
                .OrderByDescending(kv => kv.Value)
                .ThenBy(kv => Math.Abs(kv.Value - total / 2))
                .FirstOrDefault();

            if (best.Key == null)
            {
                return symptomCounts.Keys.FirstOrDefault();
            }

            return best.Key;
        }

        private void BtnYes_Click(object sender, EventArgs e)
        {
            var symptom = ExtractCurrentSymptom();
            if (symptom == null) return;

            positiveSymptoms.Add(symptom);
            askedSymptoms.Add(symptom);

            candidates = candidates
                .Where(d => d.Symptoms != null && d.Symptoms.Any(s => string.Equals(s, symptom, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            btnYes.Enabled = false;
            btnNo.Enabled = false;

            if (candidates.Count == 1)
            {
                ShowDiagnosis(candidates[0]);
                return;
            }

            if (candidates.Count == 0)
            {
                MessageBox.Show("No disease matches after that answer. Trying best available match.", "Diagnosis");
                ConcludeDiagnosisByBestMatch();
                return;
            }

            AskNextQuestion();
        }

        private void BtnNo_Click(object sender, EventArgs e)
        {
            var symptom = ExtractCurrentSymptom();
            if (symptom == null) return;

            askedSymptoms.Add(symptom);

            candidates = candidates
                .Where(d => d.Symptoms == null || !d.Symptoms.Any(s => string.Equals(s, symptom, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            btnYes.Enabled = false;
            btnNo.Enabled = false;

            if (candidates.Count == 1)
            {
                ShowDiagnosis(candidates[0]);
                return;
            }

            if (candidates.Count == 0)
            {
                MessageBox.Show("No disease matches the provided answers. Trying best available match.", "Diagnosis");
                ConcludeDiagnosisByBestMatch();
                return;
            }

            AskNextQuestion();
        }

        private string ExtractCurrentSymptom()
        {
            var text = lblQuestion.Text;
            if (string.IsNullOrWhiteSpace(text)) return null;
            var firstQuote = text.IndexOf('"');
            var lastQuote = text.LastIndexOf('"');
            if (firstQuote >= 0 && lastQuote > firstQuote)
            {
                return text.Substring(firstQuote + 1, lastQuote - firstQuote - 1).Trim();
            }
            return text.Replace("Does the crop show:", "").Replace("?", "").Trim();
        }

        private void ConcludeDiagnosisByBestMatch()
        {
            DiseaseInfo best = null;
            int maxMatches = 0;

            foreach (var d in KnowledgeBase.CropDiseases.GetValueOrDefault(cropName, new List<DiseaseInfo>()))
            {
                var diseaseSymptoms = d.Symptoms ?? Enumerable.Empty<string>();
                int matches = diseaseSymptoms.Count(s => positiveSymptoms.Contains(s));
                if (matches > maxMatches)
                {
                    maxMatches = matches;
                    best = d;
                }
            }

            if (best != null && maxMatches > 0)
            {
                ShowDiagnosis(best);
            }
            else
            {
                MessageBox.Show("Unable to confidently diagnose based on the answers provided.", "Diagnosis Result");
            }
        }

        private void ShowDiagnosis(DiseaseInfo bestMatch)
        {
            if (bestMatch == null) return;

            lblDiseaseName.Text = "Disease Name: " + bestMatch.DiseaseName;
            txtCauses.Text = bestMatch.Causes ?? string.Empty;
            txtRecommendation.Text = bestMatch.Recommendation ?? string.Empty;
            txtPrecautions.Text = bestMatch.Precautions ?? string.Empty;

            if (pbDiseaseImage.Image != null)
            {
                pbDiseaseImage.Image.Dispose();
                pbDiseaseImage.Image = null;
            }

            // Resolve candidate image paths
            var imageFileName = Path.GetFileName(bestMatch.ImagePath ?? string.Empty);
            var baseDir = AppDomain.CurrentDomain.BaseDirectory ?? Environment.CurrentDirectory;
            var imagesFolder = Path.Combine(baseDir, "images");
            var candidates = new List<string>();

            if (!string.IsNullOrWhiteSpace(imageFileName))
                candidates.Add(Path.Combine(imagesFolder, imageFileName)); // expected output folder

            if (!string.IsNullOrWhiteSpace(bestMatch.ImagePath))
            {
                // relative to base dir
                candidates.Add(Path.Combine(baseDir, bestMatch.ImagePath));
                // raw path (in case the ImagePath is already an absolute path)
                candidates.Add(bestMatch.ImagePath);
            }

            // Attempt to find the first existing file (case-insensitive file systems will be fine; on case-sensitive systems ensure names match)
            string found = candidates
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .Select(p => Path.GetFullPath(p))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault(p => File.Exists(p));

            Debug.WriteLine($"ShowDiagnosis: looking for image '{bestMatch.ImagePath}'. Candidates: {string.Join(" | ", candidates)}. Found: {found}");

            if (found != null)
            {
                try
                {
                    // open as stream to avoid locking the file for future writes
                    using var fs = new FileStream(found, FileMode.Open, FileAccess.Read, FileShare.Read);
                    pbDiseaseImage.Image = Image.FromStream(fs);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Failed to load image '{found}': {ex.Message}");
                    pbDiseaseImage.Image = null;
                }
            }
            else
            {
                // no image — keep PictureBox empty (or assign a local placeholder image if you prefer)
                pbDiseaseImage.Image = null;
            }
        }

        private void BtnRestart_Click(object sender, EventArgs e)
        {
            ResetExpertState();
            lblQuestion.Text = "Click Diagnose to start the expert Q&A.";
        }

        private void ResetExpertState()
        {
            candidates = KnowledgeBase.CropDiseases.GetValueOrDefault(cropName, new List<DiseaseInfo>()).ToList();
            askedSymptoms.Clear();
            positiveSymptoms.Clear();

            btnYes.Enabled = false;
            btnNo.Enabled = false;

            lblDiseaseName.Text = "Disease Name: ";
            txtCauses.Clear();
            txtRecommendation.Clear();
            txtPrecautions.Clear();
            if (pbDiseaseImage.Image != null)
            {
                pbDiseaseImage.Image.Dispose();
                pbDiseaseImage.Image = null;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Keep compatibility with original Reset button (if this is that button)
            ResetExpertState();
        }
    }
}
