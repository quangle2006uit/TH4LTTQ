namespace TH_4_Bai3
{
    partial class Bai5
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Bai5));
            listView1 = new ListView();
            Stt = new ColumnHeader();
            Masv = new ColumnHeader();
            NAME = new ColumnHeader();
            Khoa = new ColumnHeader();
            DTB = new ColumnHeader();
            menuStrip1 = new MenuStrip();
            cHỨCNĂNGToolStripMenuItem = new ToolStripMenuItem();
            tHÊMMỚIToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            textBox1 = new TextBox();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { Stt, Masv, NAME, Khoa, DTB });
            listView1.Location = new Point(-1, 89);
            listView1.Name = "listView1";
            listView1.Size = new Size(746, 357);
            listView1.TabIndex = 0;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // Stt
            // 
            Stt.Text = "STT";
            Stt.Width = 80;
            // 
            // Masv
            // 
            Masv.Text = "MASSV";
            Masv.Width = 150;
            // 
            // NAME
            // 
            NAME.Text = "Họ Tên";
            NAME.Width = 250;
            // 
            // Khoa
            // 
            Khoa.Text = "Khoa";
            Khoa.Width = 130;
            // 
            // DTB
            // 
            DTB.Text = "Điểm Trung Bình";
            DTB.Width = 150;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { cHỨCNĂNGToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(745, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // cHỨCNĂNGToolStripMenuItem
            // 
            cHỨCNĂNGToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { tHÊMMỚIToolStripMenuItem });
            cHỨCNĂNGToolStripMenuItem.Name = "cHỨCNĂNGToolStripMenuItem";
            cHỨCNĂNGToolStripMenuItem.Size = new Size(109, 24);
            cHỨCNĂNGToolStripMenuItem.Text = "CHỨC NĂNG";
            // 
            // tHÊMMỚIToolStripMenuItem
            // 
            tHÊMMỚIToolStripMenuItem.Image = (Image)resources.GetObject("tHÊMMỚIToolStripMenuItem.Image");
            tHÊMMỚIToolStripMenuItem.Name = "tHÊMMỚIToolStripMenuItem";
            tHÊMMỚIToolStripMenuItem.Size = new Size(224, 26);
            tHÊMMỚIToolStripMenuItem.Text = "THÊM MỚI";
            tHÊMMỚIToolStripMenuItem.Click += tHÊMMỚIToolStripMenuItem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(277, 44);
            label1.Name = "label1";
            label1.Size = new Size(136, 20);
            label1.TabIndex = 2;
            label1.Text = "Tìm Kiếm Theo Tên";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(443, 41);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(290, 27);
            textBox1.TabIndex = 3;
            textBox1.TextChanged += TimKiem;
            // 
            // Bai5
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(745, 446);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(listView1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Bai5";
            Text = "Bai5";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView listView1;
        private ColumnHeader Stt;
        private ColumnHeader Masv;
        private ColumnHeader NAME;
        private ColumnHeader Khoa;
        private ColumnHeader DTB;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem cHỨCNĂNGToolStripMenuItem;
        private ToolStripMenuItem tHÊMMỚIToolStripMenuItem;
        private Label label1;
        private TextBox textBox1;
    }
}