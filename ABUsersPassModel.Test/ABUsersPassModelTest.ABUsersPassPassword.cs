using AB.UsersPass.Model.Helpers;
using NUnit.Framework;

namespace AB.UsersPass.Model.Test
{
    [TestFixture]
    public partial class ABUsersPassModelTest
    {
        [Test]
        public void ABUsersPassPassword_IsPasswordValid1()
        {
            string[] errors = new string[] { };
            Assert.That(ABUsersPassPassword.IsPasswordValid("123", ref errors), Is.EqualTo(false));
            Assert.That(ABUsersPassPassword.IsPasswordValid("1testyyy", ref errors), Is.EqualTo(false));
            Assert.That(ABUsersPassPassword.IsPasswordValid("1Test", ref errors), Is.EqualTo(false));
            Assert.That(ABUsersPassPassword.IsPasswordValid("1Testy", ref errors), Is.EqualTo(true));
        }

        [Test]
        public void ABUsersPassPassword_BuildPassHash1()
        {
            Assert.That(ABUsersPassPassword.BuildPassHash("123"), Is.Null);
            Assert.That(ABUsersPassPassword.BuildPassHash("1Testy"), Is.Not.Null);
        }

        [Test]
        public void ABUsersPassPassword_HashPassword1()
        {
            Assert.That(ABUsersPassPassword.HashPassword("Test"), Is.Not.Null);
        }

        [Test]
        public void ABUsersPassPassword_VerifyHashedPassword1()
        {
            string hashedpassword = ABUsersPassPassword.HashPassword("Test");

            Assert.That(ABUsersPassPassword.VerifyHashedPassword("Test", hashedpassword), Is.EqualTo(true));
            Assert.That(ABUsersPassPassword.VerifyHashedPassword("Testa", hashedpassword), Is.EqualTo(false));
            Assert.That(ABUsersPassPassword.VerifyHashedPassword("Test", hashedpassword + "a"), Is.EqualTo(false));
        }

    }
}
