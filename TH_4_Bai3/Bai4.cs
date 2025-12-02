using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace TH_4_Bai3
{
    public partial class Bai4 : Form
    {
        FontDialog fontDia;
        Font font;
        bool Bold;
        bool Italic;
        bool Underline;
        Font fontMacDinh;
        public Bai4()
        {
            InitializeComponent();
            fontDia = new FontDialog();
            Bold = false;
            Italic = false;
            Underline = false;
            font = richTextBox1.Font;
            fontMacDinh = richTextBox1.Font;
            Kieu_Chu.Text = font.Name.ToString();
            Kieu_Chu.Items.Add(font.Name.ToString());
            Co_Chu.Text = font.Size.ToString();
            Co_Chu.Items.Add(font.Size.ToString());

        }

        private void đỊNHDẠNGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fontDia.ShowDialog() == DialogResult.OK)
            {
                font = fontDia.Font;

                richTextBox1.SelectionFont = font;

                if (font.Style == FontStyle.Bold)
                {
                    Bold = true;
                }

                Kieu_Chu.Text = font.Name;
                if (!Kieu_Chu.Items.Contains(font.Name))
                {
                    Kieu_Chu.Items.Add(font.Name);
                }

                Co_Chu.Text = font.Size.ToString();
                if (!Co_Chu.Items.Contains(font.Size.ToString()))
                {
                    Co_Chu.Items.Add($"{font.Size.ToString()}");
                }

            }
        }
        private void Select_Kieu_Chu(object sender, EventArgs e)
        {

            Font fontMoi = new Font(Kieu_Chu.Text, Convert.ToSingle(Co_Chu.Text), font.Style);

            richTextBox1.SelectionFont = fontMoi;
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            Bold = !Bold;
            KieuChu();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            Italic = !Italic;
            KieuChu();
        }

        private void Co_Chu_selected(object sender, EventArgs e)
        {
            Font fontMoi = new Font(Kieu_Chu.Text, Convert.ToSingle(Co_Chu.Text), font.Style);

            richTextBox1.SelectionFont = fontMoi;
        }
        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            Underline = !Underline;
            KieuChu();
        }
        private void KieuChu()
        {
            FontStyle fontStyle = FontStyle.Regular;

            if (Bold && Italic && Underline)
                fontStyle = FontStyle.Italic | FontStyle.Bold | FontStyle.Regular | FontStyle.Underline;
            else if (Italic && Underline && !Bold)
                fontStyle = FontStyle.Italic | FontStyle.Regular | FontStyle.Underline;
            else if (Italic && !Underline && Bold)
                fontStyle = FontStyle.Italic | FontStyle.Regular | FontStyle.Bold;
            else if (Bold && !Italic && Underline)
                fontStyle = FontStyle.Bold | FontStyle.Regular | FontStyle.Underline;
            else if (Bold && !Italic && !Underline)
                fontStyle = FontStyle.Bold | FontStyle.Regular;
            else if (!Bold && !Italic && Underline)
                fontStyle = FontStyle.Regular | FontStyle.Underline;
            else if (!Bold && Italic && !Underline)
                fontStyle = FontStyle.Italic | FontStyle.Regular;
            else
                fontStyle = FontStyle.Regular;
            Font fontMoi = new Font(Kieu_Chu.Text, Convert.ToSingle(Co_Chu.Text), fontStyle);
            richTextBox1.SelectionFont = fontMoi;
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = "";
            richTextBox1.Font = fontMacDinh;
            Bold = false;
            Italic = false;
            Underline = false;
            font = richTextBox1.Font;
            Kieu_Chu.Text = font.Name.ToString();
            Kieu_Chu.Items.Add(font.Name.ToString());
            Co_Chu.Text = font.Size.ToString();
            Co_Chu.Items.Add(font.Size.ToString());

        }

        private void tẬPTINToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog file = new OpenFileDialog();

            file.Filter = "Mở file rich text format |*.rtf|file txt|*.txt";
            file.Title = "Open file";

            if (file.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string duongdan = file.FileName;
                    if (Path.GetExtension(duongdan).ToLower() == ".rtf")
                    {
                        richTextBox1.LoadFile(duongdan, RichTextBoxStreamType.RichText);
                    }
                    else
                    {
                        richTextBox1.LoadFile(duongdan, RichTextBoxStreamType.PlainText);
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi mở file: " + ex.Message);
                }
            }
        }

        private void lƯUToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "rtf |*.rtf|txt |*.txt";
            saveFileDialog1.Title = "Lưu văn bản";
            saveFileDialog1.DefaultExt = "rtf";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string duongDan = saveFileDialog1.FileName;
                    if (Path.GetExtension(duongDan).ToLower() == ".rtf")
                    {
                        richTextBox1.SaveFile(duongDan, RichTextBoxStreamType.RichText);
                    }
                    else
                    {
                        File.WriteAllText(duongDan, richTextBox1.Text);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Có lỗi khi lưu: " + ex.Message);
                }
            }
        }

        private void tHOÁTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
