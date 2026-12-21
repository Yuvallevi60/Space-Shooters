using System.Linq;
using NUnit.Framework;

// The names are save keys: the literals here are on purpose, so a changed constant fails the test.
[Category("saves")]
public class StatNamesTests
{
    [Test]
    public void Constants_KeepTheSavedNames()
    {
        Assert.AreEqual("Strength", StatNames.Strength);
        Assert.AreEqual("Defense", StatNames.Defense);
        Assert.AreEqual("MaxHealth", StatNames.MaxHealth);
        Assert.AreEqual("HealRate", StatNames.HealRate);
    }

    [Test]
    public void NewPlayerStats_HasExactlyTheFourNamedStats()
    {
        var stats = new PlayerStats();

        CollectionAssert.AreEquivalent(
            new[] { "Strength", "Defense", "MaxHealth", "HealRate" },
            stats.upgradableStats.Select(s => s.Name).ToArray());
    }
}
