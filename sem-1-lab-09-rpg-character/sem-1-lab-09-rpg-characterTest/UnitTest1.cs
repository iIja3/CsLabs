using NUnit.Framework;
using lab9;
public class CharacterTests
{
    [Test]
    public void TakeDamage_DoesNotMakeHealthNegative()
    {
        var character = new Character("Mage", 100);
        character.TakeDamage(150);
        Assert.That(character.Hp, Is.EqualTo(0));
    }
}