using NUnit.Framework;

[Category("upgrades")][Category("saves")]
public class UpgradableStatTests
{
    [Test]
    public void NewStat_StartsAtMinValue()
    {
        var stat = new UpgradableStat("Speed", 2f, 10f);

        Assert.AreEqual(2f, stat.Value);
    }

    [Test]
    public void Upgrade_AddsIncrementAndReturnsTrue()
    {
        var stat = new UpgradableStat("Speed", 2f, 10f);

        bool upgraded = stat.Upgrade(3f);

        Assert.IsTrue(upgraded);
        Assert.AreEqual(5f, stat.Value);
    }

    [Test]
    public void Upgrade_ClampsAtMaxValue()
    {
        var stat = new UpgradableStat("Speed", 2f, 10f);

        stat.Upgrade(20f);

        Assert.AreEqual(10f, stat.Value);
    }

    [Test]
    public void Upgrade_AtMaxValue_ReturnsFalseAndKeepsValue()
    {
        var stat = new UpgradableStat("Speed", 2f, 10f);
        stat.Upgrade(20f);

        bool upgraded = stat.Upgrade(1f);

        Assert.IsFalse(upgraded);
        Assert.AreEqual(10f, stat.Value);
    }
}
