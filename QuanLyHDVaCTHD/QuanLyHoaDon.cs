using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyHDVaCTHD {
	[Serializable]
	internal class QuanLyHoaDon {
		private List<HoaDon> danhsachhoadon;
		private List<HangHoa> danhsachhanghoa;

		public QuanLyHoaDon() {
			TruyCapDuLieu truycapdulieu = TruyCapDuLieu.Khoitao();
			this.danhsachhoadon = truycapdulieu.Laydanhsachhoadon();
			this.danhsachhanghoa = truycapdulieu.Laydanhsachhanghoa();
		}

		public List<HoaDon> Laydanhsachhoadon() {
			return this.danhsachhoadon;
		}

		public List<HangHoa> Laydanhsachhanghoa() {
			return this.danhsachhanghoa;
		}

		private bool Kiemtratontai(string ma) {
			foreach(HoaDon hd in this.danhsachhoadon) {
				if(hd.Sohoadon == ma) {
					return true;
				}
			}
			return false;
		}

		public bool Them(HoaDon hoadonmoi) {
			if (Kiemtratontai(hoadonmoi.Sohoadon)) {
				return false;
			}
			this.danhsachhoadon.Add(hoadonmoi);
			return true;
		}

		public HangHoa Timhanghoatheoma(string ma) {
			foreach(HangHoa hh in this.danhsachhanghoa) {
				if(hh.Mahang == ma) {
					return hh;
				}
			}
			return null;
		}
	}
}
