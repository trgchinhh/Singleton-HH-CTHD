using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyHDVaCTHD {
	[Serializable]
	internal class TruyCapDuLieu {
		private static TruyCapDuLieu instance = null;
		private List<HangHoa> danhsachhanghoa;
		private List<HoaDon> danhsachhoadon;

		public TruyCapDuLieu() {
			this.danhsachhanghoa = new List<HangHoa>();
			this.danhsachhoadon  = new List<HoaDon>();
		}

		public static TruyCapDuLieu Khoitao() {
			if(instance == null) {
				instance = new TruyCapDuLieu();
			}
			return instance;
		}

		public List<HangHoa> Laydanhsachhanghoa() {
			return this.danhsachhanghoa;
		}

		public List<HoaDon> Laydanhsachhoadon() {
			return this.danhsachhoadon;
		}

		public static bool Docfile(string tenFile) {
			FileStream fs = null;
			try {
				fs = new FileStream(tenFile,
				FileMode.Open);
				BinaryFormatter bf = new BinaryFormatter();
				instance = (TruyCapDuLieu)bf.Deserialize(fs);
				fs.Close();
				return true;
			}
			catch (Exception err) {
				MessageBox.Show(err.Message);
				return false;
			}
			finally {
				if (fs != null) fs.Close();
			}
		}

		public static bool Ghifile(string tenFile) {
			FileStream fs = null;
			try {
				fs = new FileStream(tenFile,
				FileMode.Create);
				BinaryFormatter bf = new BinaryFormatter();
				bf.Serialize(fs, instance);
				fs.Close();
				return true;
			}
			catch (Exception err) {
				MessageBox.Show(err.Message);
				return false;
			}
			finally {
				if (fs != null) fs.Close();
			}
		}
	}
}
