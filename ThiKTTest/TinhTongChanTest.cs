namespace ThiKTTest;
using ThiKT;
public class TinhTongChanTest
{
    private TinhTongChan _tinhTongChan;

    [SetUp]
    public void Setup()
    {
        _tinhTongChan = new TinhTongChan();
    }

    [Test]
    public void TinhTong_KetQuaDung()
    {
        Assert.That(_tinhTongChan.TinhTong(50), Is.EqualTo(482));
    }

    [Test]
    public void TinhTong_SoAm()
    {
        Assert.That(_tinhTongChan.TinhTong(-5), Is.EqualTo(0));
    }

    [Test]
    public void TinhTong_So0()
    {
        Assert.That(_tinhTongChan.TinhTong(0), Is.EqualTo(0));
    }

    [Test]
    public void TinhTong_So1()
    {
        Assert.That(_tinhTongChan.TinhTong(1), Is.EqualTo(0));
    }

    [Test]
    public void TinhTong_Sai()
    {
        Assert.That(_tinhTongChan.TinhTong(51), Is.EqualTo(0));
    }
}
