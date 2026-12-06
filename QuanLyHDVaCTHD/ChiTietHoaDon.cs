using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyHDVaCTHD {
	[Serializable]
	internal class ChiTietHoaDon {
		private int soluong;
		private double dongia;
		private HangHoa hanghoa;

		public ChiTietHoaDon() {
			this.soluong = 0;
			this.dongia = 0;
			this.hanghoa = null;
		}

		public ChiTietHoaDon(int soluong, double dongia, HangHoa hanghoa) {
			this.soluong = soluong;
			this.dongia = dongia;
			this.hanghoa = hanghoa;
		}

		public int Soluong {
			get { return soluong; }
			set { this.soluong = value; }
		}

		public double Dongia {
			get { return this.dongia; }
			set { this.dongia = value; }
		}

		public HangHoa Hanghoa {
			get { return this.hanghoa; }
			set { this.hanghoa = value; }
		}

		public double Tinhthanhtien() {
			return (double)this.dongia * this.soluong;
		}
	}
}
