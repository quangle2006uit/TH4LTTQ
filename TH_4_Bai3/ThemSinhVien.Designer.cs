namespace TH_4_Bai3
{
    partial class ThemSinhVien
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBoxmssv = new TextBox();
            textBoxten = new TextBox();
            textBoxdtb = new TextBox();
            comboBox1 = new ComboBox();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(65, 43);
            label1.Name = "label1";
            label1.Size = new Size(116, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã Số Sinh Viên";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(65, 112);
            label2.Name = "label2";
            label2.Size = new Size(97, 20);
            label2.TabIndex = 1;
            label2.Text = "Tên Sinh Viên";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(65, 179);
            label3.Name = "label3";
            label3.Size = new Size(43, 20);
            label3.TabIndex = 2;
            label3.Text = "Khoa";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(65, 256);
            label4.Name = "label4";
            label4.Size = new Size(119, 20);
            label4.TabIndex = 3;
            label4.Text = "Điểm Trung bình";
            // 
            // textBoxmssv
            // 
            textBoxmssv.Location = new Point(236, 40);
            textBoxmssv.Name = "textBoxmssv";
            textBoxmssv.Size = new Size(296, 27);
            textBoxmssv.TabIndex = 4;
            // 
            // textBoxten
            // 
            textBoxten.Location = new Point(236, 109);
            textBoxten.Name = "textBoxten";
            textBoxten.Size = new Size(296, 27);
            textBoxten.TabIndex = 5;
            // 
            // textBoxdtb
            // 
            textBoxdtb.Location = new Point(236, 253);
            textBoxdtb.Name = "textBoxdtb";
            textBoxdtb.Size = new Size(296, 27);
            textBoxdtb.TabIndex = 7;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "KTPM", "KHMT", "HTTT", "TTNT", "MMT", "KTMT" });
            comboBox1.Location = new Point(236, 179);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(296, 28);
            comboBox1.TabIndex = 8;
            // 
            // button1
            // 
            button1.Location = new Point(364, 323);
            button1.Name = "button1";
            button1.Size = new Size(124, 35);
            button1.TabIndex = 9;
            button1.Text = "Xác Nhận";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(521, 323);
            button2.Name = "button2";
            button2.Size = new Size(124, 35);
            button2.TabIndex = 10;
            button2.Text = "Thoát";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // ThemSinhVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(657, 370);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(comboBox1);
            Controls.Add(textBoxdtb);
            Controls.Add(textBoxten);
            Controls.Add(textBoxmssv);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ThemSinhVien";
            Text = "ThemSinhVien";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBoxmssv;
        private TextBox textBoxten;
        private TextBox textBoxdtb;
        private ComboBox comboBox1;
        private Button button1;
        private Button button2;
    }
}