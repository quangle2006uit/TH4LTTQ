using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TH_4_Bai3
{
    public class SinhVienDataBase
    {
        public int STT { get; set; }
        public int MSSV { get; set; }
        public string? HoTen { get; set; }
        public string? Khoa { get; set; }
        public double DiemTB { get; set; }
        public SinhVienDataBase() {
            STT = 1;
            MSSV = 24521465;
            HoTen = "LÊ DUY QUANG";
            Khoa = "Kĩ Thuật Phần Mềm";
            DiemTB = 10.0;
        }
        public SinhVienDataBase(int sTT, int mSSV, string? hoTen, string? khoa, double diemTB)
        {
            STT = sTT;
            MSSV = mSSV;
            HoTen = hoTen;
            Khoa = khoa;
            DiemTB = diemTB;
        }

        
    }
}
