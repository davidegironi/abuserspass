using System;
using AB.UsersGroups.Model;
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
            Assert.IsFalse(ABUsersPassPassword.IsPasswordValid("123", ref errors));
            Assert.IsFalse(ABUsersPassPassword.IsPasswordValid("1testyyy", ref errors));
            Assert.IsFalse(ABUsersPassPassword.IsPasswordValid("1Test", ref errors));
            Assert.IsTrue(ABUsersPassPassword.IsPasswordValid("1Testy", ref errors));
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

            Assert.IsTrue(ABUsersPassPassword.VerifyHashedPassword("Test", hashedpassword));
            Assert.IsFalse(ABUsersPassPassword.VerifyHashedPassword("Testa", hashedpassword));
            Assert.IsFalse(ABUsersPassPassword.VerifyHashedPassword("Test", hashedpassword + "a"));
        }

    }
}
