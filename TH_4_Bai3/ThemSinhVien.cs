using Microsoft.Data.SqlClient;
using System;
using System.Collections;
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
    public partial class ThemSinhVien : Form
    {
        public ThemSinhVien()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBoxdtb.Text.Length == 0 || textBoxmssv.Text.Length == 0 || textBoxten.Text.Length == 0 || comboBox1.TabIndex == -1)
            {
                MessageBox.Show("Vui Lòng Nhập thông tin đầy đủ "!);
                return;
            }
            float diem;
            if (!float.TryParse(textBoxdtb.Text, out diem))
            {
                MessageBox.Show("Điểm Trung Bình sai !");
                return;
            }

            string conection = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=QuanLySinhVien;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";
            using (SqlConnection conn = new SqlConnection(conection))
            {
                conn.Open();
                string query = @"INSERT INTO SinhVien (MSSV , HoTen , Khoa , DiemTB)
                                  VALUES (@masv , @hoten , @khoa , @diemtb) ";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@masv", textBoxmssv.Text);
                    cmd.Parameters.AddWithValue("@hoten", textBoxten.Text);
                    cmd.Parameters.AddWithValue("@khoa", comboBox1.Text);
                    cmd.Parameters.AddWithValue("@diemtb", diem);
                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("Thêm sinh viên thành công!");

                    }
                    else
                    {
                        MessageBox.Show("Thêm thất bại!");
                    }
                }
            }
            {

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
