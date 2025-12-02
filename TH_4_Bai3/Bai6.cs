using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TH_4_Bai3
{
    public partial class Bai6 : Form
    {
        OpenFileDialog ofd;
        string duongdanstart;
        string duongdanend;
        public Bai6()
        {
            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ofd = new OpenFileDialog();
            ofd.Filter = "All files|*.*";
            ofd.Title = "Chọn File coppy";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                duongdanstart = ofd.FileName;
                textBox1.Text = ofd.FileName;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            fbd.Description = "Chọn Thư Mục Đến ";
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                string thuMucDen = fbd.SelectedPath;
                textBox2.Text = thuMucDen;


            }

        }
        private async void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Vui lòng chọn File cần copy trước!");
                return;
            }

            if (string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("Vui lòng chọn Thư mục đến  trước!");
                return;
            }
            string tenFile = System.IO.Path.GetFileName(textBox1.Text);
            string duongDanMoi = System.IO.Path.Combine(textBox2.Text, tenFile);

            progressBar1.Value = 0;
            button3.Enabled = false;

            try
            {
                await CopyFileProgressBar(textBox1.Text, duongDanMoi);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message);
            }
            finally
            {

                button3.Enabled = true;
            }

        }
        private async Task CopyFileProgressBar(string sourceFile, string destFile)
        {
            byte[] buffer = new byte[1024 * 1024];
            int bytesRead;

            using (FileStream sourceStream = new FileStream(sourceFile, FileMode.Open, FileAccess.Read))
            using (FileStream destStream = new FileStream(destFile, FileMode.Create, FileAccess.Write))
            {
                long totalBytes = sourceStream.Length;
                long totalRead = 0;

                while ((bytesRead = await sourceStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                {
                    await destStream.WriteAsync(buffer, 0, bytesRead);

                    totalRead += bytesRead;
                    int percentage = (int)((totalRead * 100) / totalBytes);

                    progressBar1.Value = percentage;

                }
            }
        }

    }
}
