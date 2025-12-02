namespace TH_4_Bai3
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer timer2;
        public Form1()
        {
            InitializeComponent();
            timer2 = new System.Windows.Forms.Timer();
            timer2.Start();
            timer2.Interval = 1000;
            timer2.Tick += TG_Troi;
        }
        private void TG_Troi(object sender, EventArgs e)
        {
            DateTime time = DateTime.Now;
            string s = $"Hôm nay là ngày {time.Date}/{time.Month}/{time.Year} - Bây giờ là {time.ToString("hh:mm:ss tt")}";
            toolStripStatusLabel1.Text = s;
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Media Files|*.avi;*.mpeg;*.wav;*.midi;*.mp4;*.mp3|All Files|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                axWindowsMediaPlayer1.URL = openFileDialog.FileName;
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
