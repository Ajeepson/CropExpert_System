namespace CropExpert_System
{
    partial class DiagnosisForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblCropName = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            btnReset = new Button();
            btnDiagnose = new Button();
            clbSymptoms = new CheckedListBox();
            lblQuestion = new Label();
            panel3 = new Panel();
            pbDiseaseImage = new PictureBox();
            txtPrecautions = new TextBox();
            txtRecommendation = new TextBox();
            txtCauses = new TextBox();
            lblDiseaseName = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbDiseaseImage).BeginInit();
            SuspendLayout();
            // 
            // lblCropName
            // 
            lblCropName.AutoSize = true;
            lblCropName.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCropName.ForeColor = Color.DarkGray;
            lblCropName.Location = new Point(284, 23);
            lblCropName.Name = "lblCropName";
            lblCropName.Size = new Size(110, 45);
            lblCropName.TabIndex = 0;
            lblCropName.Text = "label1";
            lblCropName.Click += lblCropName_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkGreen;
            panel1.Controls.Add(lblCropName);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(978, 80);
            panel1.TabIndex = 3;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(btnReset);
            panel2.Controls.Add(btnDiagnose);
            panel2.Controls.Add(clbSymptoms);
            panel2.Controls.Add(lblQuestion);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 80);
            panel2.Name = "panel2";
            panel2.Size = new Size(480, 664);
            panel2.TabIndex = 4;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(250, 582);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(143, 48);
            btnReset.TabIndex = 3;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += button1_Click;
            // 
            // btnDiagnose
            // 
            btnDiagnose.BackColor = Color.ForestGreen;
            btnDiagnose.FlatStyle = FlatStyle.Flat;
            btnDiagnose.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDiagnose.ForeColor = Color.WhiteSmoke;
            btnDiagnose.Location = new Point(30, 582);
            btnDiagnose.Name = "btnDiagnose";
            btnDiagnose.Size = new Size(129, 48);
            btnDiagnose.TabIndex = 2;
            btnDiagnose.Text = "Diagnose";
            btnDiagnose.UseVisualStyleBackColor = false;
            btnDiagnose.Click += btnDiagnose_Click;
            // 
            // clbSymptoms
            // 
            clbSymptoms.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            clbSymptoms.FormattingEnabled = true;
            clbSymptoms.Location = new Point(49, 85);
            clbSymptoms.Name = "clbSymptoms";
            clbSymptoms.Size = new Size(287, 376);
            clbSymptoms.TabIndex = 1;
            // 
            // lblQuestion
            // 
            lblQuestion.AutoSize = true;
            lblQuestion.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuestion.Location = new Point(54, 22);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(322, 28);
            lblQuestion.TabIndex = 0;
            lblQuestion.Text = "Select the symptoms you observe";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(pbDiseaseImage);
            panel3.Controls.Add(txtPrecautions);
            panel3.Controls.Add(txtRecommendation);
            panel3.Controls.Add(txtCauses);
            panel3.Controls.Add(lblDiseaseName);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(480, 80);
            panel3.Name = "panel3";
            panel3.Size = new Size(498, 664);
            panel3.TabIndex = 5;
            // 
            // pbDiseaseImage
            // 
            pbDiseaseImage.BorderStyle = BorderStyle.FixedSingle;
            pbDiseaseImage.Location = new Point(15, 44);
            pbDiseaseImage.Name = "pbDiseaseImage";
            pbDiseaseImage.Size = new Size(362, 259);
            pbDiseaseImage.SizeMode = PictureBoxSizeMode.StretchImage;
            pbDiseaseImage.TabIndex = 4;
            pbDiseaseImage.TabStop = false;
            // 
            // txtPrecautions
            // 
            txtPrecautions.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPrecautions.Location = new Point(15, 541);
            txtPrecautions.Multiline = true;
            txtPrecautions.Name = "txtPrecautions";
            txtPrecautions.ReadOnly = true;
            txtPrecautions.ScrollBars = ScrollBars.Vertical;
            txtPrecautions.Size = new Size(455, 46);
            txtPrecautions.TabIndex = 3;
            // 
            // txtRecommendation
            // 
            txtRecommendation.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtRecommendation.Location = new Point(15, 415);
            txtRecommendation.Multiline = true;
            txtRecommendation.Name = "txtRecommendation";
            txtRecommendation.ReadOnly = true;
            txtRecommendation.ScrollBars = ScrollBars.Vertical;
            txtRecommendation.Size = new Size(455, 46);
            txtRecommendation.TabIndex = 2;
            // 
            // txtCauses
            // 
            txtCauses.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtCauses.Location = new Point(15, 309);
            txtCauses.Multiline = true;
            txtCauses.Name = "txtCauses";
            txtCauses.ReadOnly = true;
            txtCauses.ScrollBars = ScrollBars.Vertical;
            txtCauses.Size = new Size(455, 46);
            txtCauses.TabIndex = 1;
            // 
            // lblDiseaseName
            // 
            lblDiseaseName.AutoSize = true;
            lblDiseaseName.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDiseaseName.ForeColor = Color.ForestGreen;
            lblDiseaseName.Location = new Point(3, 0);
            lblDiseaseName.Name = "lblDiseaseName";
            lblDiseaseName.Size = new Size(181, 32);
            lblDiseaseName.TabIndex = 0;
            lblDiseaseName.Text = "Disease Name:";
            // 
            // DiagnosisForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Honeydew;
            ClientSize = new Size(978, 744);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            MaximizeBox = false;
            MaximumSize = new Size(1000, 800);
            MinimumSize = new Size(1000, 600);
            Name = "DiagnosisForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Crop Disease Diagnosis";
            Load += DiagnosisForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbDiseaseImage).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblCropName;
        private Panel panel1;
        private Panel panel2;
        private CheckedListBox clbSymptoms;
        private Label lblQuestion;
        private Button btnDiagnose;
        private Panel panel3;
        private TextBox txtCauses;
        private Label lblDiseaseName;
        private PictureBox pbDiseaseImage;
        private TextBox txtPrecautions;
        private TextBox txtRecommendation;
        private Button btnReset;
    }
}