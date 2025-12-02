using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace TH_4_Bai3
{
    public partial class Bai5 : Form
    {
        string conection;
        public Bai5()
        {
            InitializeComponent();
            LayDuLieu();
        }
        private void LayDuLieu()
        {
            conection = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=QuanLySinhVien;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";
            using (SqlConnection conn = new SqlConnection(conection))
            {
                conn.Open();
                string coman = @"SELECT * 
                                FROM SinhVien
                                ORDER BY STT";
                SqlCommand cmd = new SqlCommand(coman, conn);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int stt = Convert.ToInt32(reader["STT"]);
                        int masv = Convert.ToInt32(reader["MSSV"]);
                        string hoten = reader["HoTen"].ToString();
                        string khoa = reader["Khoa"].ToString();
                        double diemtb = Convert.ToDouble(reader["DiemTB"]);
                        ListViewItem item = new ListViewItem(stt.ToString());

                        item.SubItems.Add(masv.ToString());     // Cột 2: Masv
                        item.SubItems.Add(hoten);               // Cột 3: Name
                        item.SubItems.Add(khoa);                // Cột 4: Khoa
                        item.SubItems.Add(diemtb.ToString());   // Cột 5: DTB

                        // 3. Đẩy dòng vừa tạo lên giao diện ListView
                        // (Giả sử ListView của bạn tên là listView1)
                        listView1.Items.Add(item);
                    }
                }
            }
        }

        private void TimKiem(object sender, EventArgs e)
        {
            if (textBox1.Text == "") { LayDuLieu(); return; }
            listView1.Items.Clear();
            string text = textBox1.Text;
            using (SqlConnection conn = new SqlConnection(conection))
            {
                conn.Open();
                string coman = @"SELECT * 
                                FROM SinhVien
                                WHERE HoTen like @hoten
                                ORDER BY STT";
                using (SqlCommand cmd = new SqlCommand(coman, conn))
                {
                    cmd.Parameters.AddWithValue("@hoten", "%" + text + "%");
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ListViewItem item = new ListViewItem(reader["STT"].ToString());
                            item.SubItems.Add((Convert.ToInt32(reader["MSSV"])).ToString());
                            item.SubItems.Add(reader["HoTen"].ToString()); // Cột 2
                            item.SubItems.Add(reader["Khoa"].ToString());   // Cột 3
                            item.SubItems.Add(reader["DiemTB"].ToString());  // Cột 4
                            listView1.Items.Add(item);
                        }
                    }
                }

            }
        }

        private void tHÊMMỚIToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ThemSinhVien tsv    = new ThemSinhVien();
            tsv.ShowDialog();
            LayDuLieu();
        }
    }
}
