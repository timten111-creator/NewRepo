using ThiKT;

namespace ThiKTTest;

public class NhanVienSerViceTest
{
    private NhanVienSerVice _nhanVienSerVice;
    [SetUp]
    public void Setup()
    {
        _nhanVienSerVice = new NhanVienSerVice();
        _nhanVienSerVice.ThemNhanVien(new NhanVien
        {
            MaNV = "nv001",
            Ten = "Nguyen Van A",
            Tuoi = 25,
            Luong = 8000,
            SoNamLamViec = 4,
            PhongBan = "CNTT"
        });
    }

    [Test]
    public void SuaNhanVienTrue()
    {
        var nvMoi = new NhanVien
        {
            MaNV = "nv001",
            Ten = "Nguyen Van B",
            Tuoi = 26,
            Luong = 8500,
            SoNamLamViec = 5,
            PhongBan = "HD"
        };
        Assert.That(_nhanVienSerVice.SuaNhanVien(nvMoi), Is.True);
    }
    [Test]
    public void SuaNhanVien_KhongTonTai()
    {
        var nvMoi = new NhanVien
        {
            MaNV = "nv004",
            Ten = "Nguyen Van B",
            Luong = 8500,
            SoNamLamViec = 5,
            PhongBan = "HD"
        };
        Assert.That(_nhanVienSerVice.SuaNhanVien(nvMoi), Is.False);
    }
    [Test]
    public void SuaNhanVien_TrongPhongBan()
    {
        var nvMoi = new NhanVien
        {
            MaNV = "nv001",
            Ten = "Nguyen Van B",
            Tuoi = 26,
            Luong = 8500,
            SoNamLamViec = 5,
            PhongBan = "HD"
        };
        Assert.That(_nhanVienSerVice.SuaNhanVien(nvMoi), Is.True);
    }
    [Test]
    public void SuaNhanVien_TrongMaNV()
    {
        var nvMoi = new NhanVien
        {
            MaNV = "",
            Ten = "Nguyen Van B",
            Tuoi = 26,
            Luong = 8500,
            SoNamLamViec = 5,
            PhongBan = "HD"
        };
        Assert.Throws<ArgumentException>(() => _nhanVienSerVice.SuaNhanVien(nvMoi));
    }
    [Test]
    public void SuaNhanVien_TrongTenNV()
    {
        var nvMoi = new NhanVien
        {
            MaNV = "nv001",
            Ten = "",
            Tuoi = 26,
            Luong = 8500,
            SoNamLamViec = 5,
            PhongBan = "HD"
        };
        Assert.Throws<ArgumentException>(() => _nhanVienSerVice.SuaNhanVien(nvMoi));
    }
}
