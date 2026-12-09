#if NETFRAMEWORK
using AB.UsersPass.Model.Entity;
#else
using AB.UsersPass.Model.Entity.Models;
#endif
#if NETFRAMEWORK
using AB.UsersGroups.Model.Entity;
#else
using AB.UsersGroups.Model.Entity.Models;
#endif
using NUnit.Framework;
using System;
using System.Runtime.InteropServices;

namespace AB.UserLogin.Test
{
    [TestFixture]
    public partial class ABUserLoginPassTest
    {
        [Test]
        public void UserExists1()
        {
            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUserLoginPass.HashPassword(GetRandomString(8));

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_name = passusers_name;
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            Assert.That(userloginpass.UserExists(passusers.passusers_username), Is.EqualTo(true));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void IsUserEnabled1()
        {
            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUserLoginPass.HashPassword(GetRandomString(8));

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_name = passusers_name;
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            Assert.That(userloginpass.IsUserEnabled(passusers.passusers_username), Is.EqualTo(true));

            passusers.passusers_enabled = false;
            userspassmodel.PassUsers.Update(passusers);

            Assert.That(userloginpass.IsUserEnabled(passusers.passusers_username), Is.EqualTo(false));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void GetId1()
        {
            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUserLoginPass.HashPassword(GetRandomString(8));

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_name = passusers_name;
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            Assert.That(userloginpass.GetId(passusers.passusers_username), Is.EqualTo(passusers.passusers_id));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void GetUserId1()
        {
            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUserLoginPass.HashPassword(GetRandomString(8));

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_name = passusers_name;
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            Assert.That(userloginpass.GetUserId(passusers.passusers_username), Is.EqualTo(passusers.users_id));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void GetName1()
        {
            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUserLoginPass.HashPassword(GetRandomString(8));

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_name = passusers_name;
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            Assert.That(userloginpass.GetName(passusers.passusers_username), Is.EqualTo(passusers.passusers_name));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void GetUsername1()
        {
            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUserLoginPass.HashPassword(GetRandomString(8));

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_name = passusers_name;
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            Assert.That(userloginpass.GetUsername(passusers.passusers_username), Is.EqualTo(passusers.passusers_username));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void GetEmail1()
        {
            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUserLoginPass.HashPassword(GetRandomString(8));

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_name = passusers_name;
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            Assert.That(userloginpass.GetEmail(passusers.passusers_username), Is.EqualTo(passusers.passusers_email));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void GetNumWrongLogin1()
        {
            string plainpassword = GetRandomString(8);

            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUserLoginPass.HashPassword(plainpassword);

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_name = passusers_name;
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            Assert.That(userloginpass.GetNumWrongLogin(passusers.passusers_username), Is.EqualTo(-1));

            userloginpass.Login(passusers.passusers_username, plainpassword);

            Assert.That(userloginpass.GetNumWrongLogin(passusers.passusers_username), Is.EqualTo(0));

            userloginpass.Login(passusers.passusers_username, plainpassword + "x");
            userloginpass.Login(passusers.passusers_username, plainpassword + "x");

            Assert.That(userloginpass.GetNumWrongLogin(passusers.passusers_username), Is.EqualTo(2));

            userloginpass.Login(passusers.passusers_username, plainpassword);

            Assert.That(userloginpass.GetNumWrongLogin(passusers.passusers_username), Is.EqualTo(0));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void GetLastLoginInfo1()
        {
            string plainpassword = GetRandomString(8);

            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUserLoginPass.HashPassword(plainpassword);

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_name = passusers_name;
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            Assert.That(userloginpass.GetLastLoginInfo(passusers.passusers_username), Is.Null.Or.Empty);

            userloginpass.Login(passusers.passusers_username, plainpassword);

            Assert.That(userloginpass.GetLastLoginInfo(passusers.passusers_username), Is.Not.Null.Or.Empty);

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void GetChangePasswordAtFirstLogin1()
        {
            string plainpassword = GetRandomString(8);

            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUserLoginPass.HashPassword(plainpassword);

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_name = passusers_name;
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            Assert.That(userloginpass.GetChangePasswordAtFirstLogin(passusers.passusers_username), Is.EqualTo(true));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void GetRequestNewPassword1()
        {
            string plainpassword = GetRandomString(8);

            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUserLoginPass.HashPassword(plainpassword);

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_name = passusers_name;
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            Assert.That(userloginpass.GetRequestNewPassword(passusers.passusers_username), Is.EqualTo(false));

            userloginpass.RequestNewPassword(passusers.passusers_username);
            Assert.That(userloginpass.GetRequestNewPassword(passusers.passusers_username), Is.EqualTo(true));

            userloginpass.Login(passusers.passusers_username, plainpassword);

            Assert.That(userloginpass.GetRequestNewPassword(passusers.passusers_username), Is.EqualTo(false));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void GetRequestNewPasswordToken1()
        {
            string plainpassword = GetRandomString(8);

            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUserLoginPass.HashPassword(plainpassword);

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_name = passusers_name;
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            Assert.That(userloginpass.GetRequestNewPasswordToken(passusers.passusers_username), Is.Null.Or.Empty);

            userloginpass.RequestNewPassword(passusers.passusers_username);
            string token1 = userloginpass.GetRequestNewPasswordToken(passusers.passusers_username);
            Assert.That(token1, Is.Not.Null.Or.Empty);

            userloginpass.RequestNewPassword(passusers.passusers_username);
            string token2 = userloginpass.GetRequestNewPasswordToken(passusers.passusers_username);
            Assert.That(token2, Is.Not.Null.Or.Empty);
            Assert.That(token1.CompareTo(token2), Is.Not.EqualTo(0));

            userloginpass.Login(passusers.passusers_username, plainpassword);

            Assert.That(userloginpass.GetRequestNewPasswordToken(passusers.passusers_username), Is.Null.Or.Empty);

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }


        [Test]
        public void Login1()
        {
            string plainpassword = GetRandomString(8);

            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUserLoginPass.HashPassword(plainpassword);

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_name = passusers_name;
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            Assert.That(userloginpass.Login(passusers.passusers_username, plainpassword), Is.EqualTo(true));

            Assert.That(userloginpass.Login(passusers.passusers_username, plainpassword + "x"), Is.EqualTo(false));

            passusers.passusers_enabled = false;
            userspassmodel.PassUsers.Update(passusers);

            Assert.That(userloginpass.Login(passusers.passusers_username, plainpassword), Is.EqualTo(false));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void Login2_DisableUser()
        {
            string plainpassword = GetRandomString(8);

            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUserLoginPass.HashPassword(plainpassword);

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_name = passusers_name;
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            Assert.That(userloginpass.IsUserEnabled(passusers.passusers_username), Is.EqualTo(true));

            for (int i = 0; i < ABUserLoginPass.MaxNumWrongLogin; i++)
                userloginpass.Login(passusers.passusers_username, plainpassword + "x");

            Assert.That(userloginpass.IsUserEnabled(passusers.passusers_username), Is.EqualTo(false));

            Assert.That(userloginpass.Login(passusers.passusers_username, plainpassword), Is.EqualTo(false));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void ChangePassword1()
        {
            string plainpassword = GetRandomString(8);
            string plainpassword2 = "123456Aa";
            string[] errors = new string[] { };

            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUserLoginPass.HashPassword(plainpassword);

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_name = passusers_name;
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            Assert.That(userloginpass.GetChangePasswordAtFirstLogin(passusers.passusers_username), Is.EqualTo(true));

            Assert.That(userloginpass.Login(passusers.passusers_username, plainpassword2), Is.EqualTo(false));

            errors = new string[] { };
            Assert.That(userloginpass.ChangePassword(passusers.passusers_username, plainpassword, plainpassword + "1", plainpassword + "2", ref errors), Is.EqualTo(false));

            errors = new string[] { };
            Assert.That(userloginpass.ChangePassword(passusers.passusers_username, plainpassword, plainpassword2, plainpassword2, ref errors), Is.EqualTo(true));

            Assert.That(userloginpass.GetChangePasswordAtFirstLogin(passusers.passusers_username), Is.EqualTo(false));

            Assert.That(userloginpass.Login(passusers.passusers_username, plainpassword2), Is.EqualTo(true));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void RequestNewPassword1()
        {
            string plainpassword = GetRandomString(8);

            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUserLoginPass.HashPassword(plainpassword);

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_name = passusers_name;
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            Assert.That(userloginpass.GetRequestNewPassword(passusers.passusers_username), Is.EqualTo(false));

            Assert.That(userloginpass.RequestNewPassword(passusers.passusers_username), Is.EqualTo(true));
            Assert.That(userloginpass.GetRequestNewPassword(passusers.passusers_username), Is.EqualTo(true));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void ChangePasswordFromRequest1()
        {
            string plainpassword = GetRandomString(8);
            string plainpassword2 = "123456Aa";
            string[] errors = new string[] { };

            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUserLoginPass.HashPassword(plainpassword);

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_name = passusers_name;
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            Assert.That(userloginpass.Login(passusers.passusers_username, plainpassword2), Is.EqualTo(false));

            userloginpass.RequestNewPassword(passusers.passusers_username);
            string token1 = userloginpass.GetRequestNewPasswordToken(passusers.passusers_username);

            errors = new string[] { };
            Assert.That(userloginpass.ChangePasswordFromRequest(passusers.passusers_username, token1, plainpassword2, plainpassword2, ref errors), Is.EqualTo(true));

            Assert.That(userloginpass.GetRequestNewPassword(passusers.passusers_username), Is.EqualTo(false));
            Assert.That(userloginpass.GetRequestNewPasswordToken(passusers.passusers_username), Is.Null.Or.Empty);

            Assert.That(userloginpass.Login(passusers.passusers_username, plainpassword2), Is.EqualTo(true));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void GetMainUserId1()
        {
            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUserLoginPass.HashPassword(GetRandomString(8));

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_name = passusers_name;
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            Assert.That(userloginpass.GetMainUserId(passusers_username), Is.Not.EqualTo(null));

            ugp_users users = usersgroupsmodel.Users.FirstOrDefault(r => r.users_username == passusers_username);
            Assert.That(userloginpass.GetMainUserId(passusers_username), Is.EqualTo(users.users_id));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void AddUser1()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                string passusers_username = GetRandomString(8);
                string passusers_name = GetRandomString(8);
                string passusers_passhash = ABUserLoginPass.HashPassword(GetRandomString(8));

                Assert.That(userloginpass.GetMainUserId(passusers_username), Is.EqualTo(null));

                Nullable<int> passusers_id = userloginpass.AddUser(passusers_username, "test@test.com", passusers_name, passusers_passhash, true);
                Assert.That(passusers_id, Is.Not.EqualTo(null));

                ugp_passusers passusers = userspassmodel.PassUsers.FirstOrDefault(r => r.passusers_username == passusers_username);
                Assert.That(passusers_id, Is.EqualTo(passusers.passusers_id));

                Assert.That(userloginpass.GetUserId(passusers_username), Is.EqualTo(userloginpass.GetMainUserId(passusers_username)));
                Assert.That(userloginpass.IsUserEnabled(passusers_username), Is.EqualTo(false));

                userspassmodel.PassUsers.RemoveWithUser(passusers);
            }
            else
            {
                Assert.Ignore("ABUserLoginPass.AddUser is supported only on Windows.");
            }
        }

        [Test]
        public void RemoveUser1()
        {
            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUserLoginPass.HashPassword(GetRandomString(8));

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_name = passusers_name;
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            Assert.That(userloginpass.RemoveUser(passusers_username), Is.EqualTo(true));

            Assert.That(userspassmodel.PassUsersExtra.Any(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == "USRR"), Is.EqualTo(true));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

    }
}
