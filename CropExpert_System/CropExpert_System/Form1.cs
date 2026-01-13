using System;

namespace CropExpert_System
{
    public partial class Form1 : Form
    {
        int progress = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            timer1.Interval = 50; // smooth loading
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            progress += 1;
            progressBar1.Value = progress;

            if (progress >= 100)
            {
                timer1.Stop();
                this.Hide();

                vid_form main = new vid_form(); // your main system form
                main.Show();
            }
        }
    }
}
