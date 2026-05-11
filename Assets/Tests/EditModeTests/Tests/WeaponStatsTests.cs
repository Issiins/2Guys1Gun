using NUnit.Framework;
using Weapons;

public class WeaponStatsTests
{
    private WeaponStats _pistol;
    private WeaponStats _shotgun;
    private WeaponStats _rifle;
    private WeaponStats _smg;

    [SetUp]
    public void Setup()
    {
        _pistol = new WeaponStats(WeaponType.Pistol);
        _shotgun = new WeaponStats(WeaponType.Shotgun);
        _rifle = new WeaponStats(WeaponType.Rifle);
        _smg = new WeaponStats(WeaponType.SMG);
    }

    [Test]
    public void AllWeapons_HavePositiveStats([Values] WeaponType type)
    {
        var stats = new WeaponStats(type);
        Assert.Greater(stats.Damage, 0f);
        Assert.Greater(stats.MagazineSize, 0);
        Assert.Greater(stats.BulletRange, 0f);
        Assert.Greater(stats.Weight, 0f);
    }

    [Test]
    public void AutomaticWeapons_HavePositiveFireRate()
    {
        Assert.Greater(_rifle.FireRate, 0);
        Assert.Greater(_smg.FireRate, 0);
    }

    [Test]
    public void SemiAutoWeapons_HaveZeroFireRate()
    {
        Assert.AreEqual(0, _pistol.FireRate);
        Assert.AreEqual(0, _shotgun.FireRate);
    }

    [Test]
    public void LongRangeWeapons_HaveGreaterRangeThanShortRange()
    {
        Assert.Greater(_rifle.BulletRange, _shotgun.BulletRange);
        Assert.Greater(_pistol.BulletRange, _smg.BulletRange);
    }

    [Test]
    public void HighFireRate_WeaponHasLowerDamage()
    {
        Assert.Greater(_pistol.Damage, _smg.Damage);
        Assert.Greater(_shotgun.Damage, _smg.Damage);
    }

    [Test]
    public void Shotgun_MagazineSize_IsDivisibleByThree()
    {
        Assert.AreEqual(0, _shotgun.MagazineSize % 3);
    }
}