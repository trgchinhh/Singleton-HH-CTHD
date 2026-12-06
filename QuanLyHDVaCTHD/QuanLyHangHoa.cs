using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyHDVaCTHD {
	[Serializable]
	internal class QuanLyHangHoa {
		private List<HangHoa> danhsachhanghoa;

		public QuanLyHangHoa() {
			TruyCapDuLieu truycapdulieu = TruyCapDuLieu.Khoitao();
			this.danhsachhanghoa = truycapdulieu.Laydanhsachhanghoa();
		}

		public List<HangHoa> Laydanhsachhanghoa() {
			return this.danhsachhanghoa;
		}

		public bool Kiemtratontai(string ma) {
			foreach(HangHoa hh in this.danhsachhanghoa) {
				if(hh.Mahang == ma) {
					return true;
				}
			}
			return false;
		}

		public bool Them(HangHoa hanghoamoi) {
			if (Kiemtratontai(hanghoamoi.Mahang)) {
				return false;
			}
			this.danhsachhanghoa.Add(hanghoamoi);
			return true;
		}

		public bool Xoa(string ma) {
			if (!Kiemtratontai(ma)) {
				return false;
			}
			foreach(HangHoa hh in this.danhsachhanghoa) {
				if(hh.Mahang == ma) {
					this.danhsachhanghoa.Remove(hh);
					break;
				}
			}
			return true;
		}

		public bool Sua(HangHoa hanghoamoi) {
			if (!Kiemtratontai(hanghoamoi.Mahang)) {
				return false;
			}
			foreach(HangHoa hh in this.danhsachhanghoa) {
				if(hh.Mahang == hanghoamoi.Mahang) {
					hh.Tenhang = hanghoamoi.Tenhang;
					hh.Donvitinh = hanghoamoi.Donvitinh;
					hh.Dongia = hanghoamoi.Dongia;
					break;
				}
			}
			return true;
		}
	}
}
