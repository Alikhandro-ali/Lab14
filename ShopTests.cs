using NUnit.Framework;
namespace Lab14;
[TestFixture]
public class ShopTests {
    [Test, Category("Smoke"), Category("Regression")]
    public void ValidLogin() => Assert.That(Shop.Login("standard_user", "secret_sauce"), Is.True);
    [Test, Category("Regression")]
    public void WrongPassword() => Assert.That(Shop.Login("standard_user", "wrong"), Is.False);
    [Test, Category("Regression")]
    public void EmptyFields() => Assert.That(Shop.Login("", ""), Is.False);
    [Test, Category("Smoke"), Category("Regression")]
    public void OrderTotal() => Assert.That(Shop.Total(100, 2), Is.EqualTo(200));
    [Test, Category("Regression")]
    public void NegativeQuantity() => Assert.Throws<ArgumentOutOfRangeException>(() => Shop.Total(100, -1));
}
[TestFixture] public class AdditionalRegressionTests { [Test, Category("Regression")] public void ZeroQuantity() { Assert.That(Shop.Total(100, 0), Is.EqualTo(0)); } }
