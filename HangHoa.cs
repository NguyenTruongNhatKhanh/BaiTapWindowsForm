using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapWindowsForm
{
    class HangHoa
    {
        public string MaHang { get; set; }
        public string TenHang { get; set; }
        public string DVT { get; set; }
        public int SoLuong { get; set; }
        public int DonGia { get; set; }
        //Hàm khởi tạo không có tham số.
        public HangHoa()
        {

        }
        //Phương thức: HienThi (hiển thị tất cả thông tin của hàng hóa)
        public string HienThi()
        {
            return string.Format("{1},{2},{3},{4}", MaHang, TenHang, DVT, DonGia);
        }
    }
}
