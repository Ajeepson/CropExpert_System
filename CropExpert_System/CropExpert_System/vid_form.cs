using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AxWMPLib;
using System.IO;


namespace CropExpert_System
{
    public partial class vid_form : Form
    {
        public vid_form()
        {
            InitializeComponent();
        }


        private void axWindowsMediaPlayer1_Enter(object sender, EventArgs e)
        {

        }

        private void vid_form_Load(object sender, EventArgs e)
        {
            string path = Path.Combine(Application.StartupPath, "vid1.mp4");

            axWindowsMediaPlayer1.uiMode = "none";
            axWindowsMediaPlayer1.enableContextMenu = false;
            axWindowsMediaPlayer1.stretchToFit = true;

            axWindowsMediaPlayer1.URL = path;
        }
        private void Player_PlayStateChange(object sender, _WMPOCXEvents_PlayStateChangeEvent e)
        {
            // 8 = Media ended
            if (e.newState == 8)
            {
                axWindowsMediaPlayer1.close();
                this.Hide();

                MenuForm menu = new MenuForm();
                menu.Show();
            }
        }

        private void axWindowsMediaPlayer1_PlayStateChange(object sender, _WMPOCXEvents_PlayStateChangeEvent e)
        {
            // 8 = Media ended
            if (e.newState == 8)
            {
                axWindowsMediaPlayer1.close();

                this.Hide();   // hide video form immediately

                MenuForm menu = new MenuForm();
                menu.Show();
            }
        }
    }
}