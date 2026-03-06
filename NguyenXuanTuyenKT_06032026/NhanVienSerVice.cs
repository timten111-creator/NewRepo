using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThiKT
{
     public class NhanVienSerVice
    {
        private List<NhanVien> _list = new List<NhanVien>();
        public void ThemNhanVien(NhanVien nv)
        {
            _list.Add(nv);
        }
        public bool SuaNhanVien(NhanVien suaNV)
        {
            if
                (string.IsNullOrEmpty(suaNV.MaNV) || string.IsNullOrEmpty(suaNV.Ten) || string.IsNullOrEmpty(suaNV.PhongBan))
            {
                throw new ArgumentException("Không được để trống");
            }
            var NVTonTai = _list.FirstOrDefault(nv => nv.MaNV == suaNV.MaNV);
            if (NVTonTai == null) return false;

            NVTonTai.Ten = suaNV.Ten;
            NVTonTai.Tuoi = suaNV.Tuoi;
            NVTonTai.Luong = suaNV.Luong;
            NVTonTai.SoNamLamViec = suaNV.SoNamLamViec;
            NVTonTai.PhongBan = suaNV.PhongBan;
            return true;
        }
    }
}
