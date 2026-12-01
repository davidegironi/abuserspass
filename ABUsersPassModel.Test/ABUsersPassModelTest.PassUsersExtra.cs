#if NETFRAMEWORK
using AB.UsersPass.Model.Entity;
#else
using AB.UsersPass.Model.Entity.Models;
#endif
using AB.UsersPass.Model.Helpers;
using NUnit.Framework;
using System;
using System.Linq;

namespace AB.UsersPass.Model.Test
{
    [TestFixture]
    public partial class ABUsersPassModelTest
    {

        [Test]
        public void PassUsersExtra_CanAdd1()
        {
            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUsersPassPassword.HashPassword(GetRandomString(8));

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_name = passusers_name;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;

            userspassmodel.PassUsers.Add(passusers);

            ugp_passusersextra passusersextra = new ugp_passusersextra();
            passusersextra.passusers_id = passusers.passusers_id;
            passusersextra.passusersextra_datetime = DateTime.Now;
            Assert.That(userspassmodel.PassUsersExtra.CanAdd(passusersextra), Is.EqualTo(false));
            passusersextra.passusersextra_key = GetRandomString(4);
            Assert.That(userspassmodel.PassUsersExtra.CanAdd(passusersextra), Is.EqualTo(true));

            userspassmodel.PassUsersExtra.Add(passusersextra);

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void PassUsersExtra_UpdateChangePasswordAtFirstLogin1()
        {
            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUsersPassPassword.HashPassword(GetRandomString(8));

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_name = passusers_name;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            Assert.That(userspassmodel.PassUsersExtra.Count(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.ChangePasswordAtFirstLoginKey), Is.EqualTo(1));

            userspassmodel.PassUsersExtra.Remove(userspassmodel.PassUsersExtra.List(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.ChangePasswordAtFirstLoginKey).ToArray());

            Assert.That(userspassmodel.PassUsersExtra.Count(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.ChangePasswordAtFirstLoginKey), Is.EqualTo(0));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void PassUsersExtra_UpdateRequestNewPassword1()
        {
            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUsersPassPassword.HashPassword(GetRandomString(8));

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_name = passusers_name;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            userspassmodel.PassUsersExtra.UpdateRequestNewPassword(passusers.passusers_id);
            Assert.That(userspassmodel.PassUsersExtra.Count(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.RequestNewPasswordKey), Is.EqualTo(1));
            userspassmodel.PassUsersExtra.UpdateRequestNewPassword(passusers.passusers_id);
            Assert.That(userspassmodel.PassUsersExtra.Count(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.RequestNewPasswordKey), Is.EqualTo(1));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void PassUsersExtra_UpdateRequestNewPasswordToken()
        {
            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUsersPassPassword.HashPassword(GetRandomString(8));

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_name = passusers_name;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            userspassmodel.PassUsersExtra.UpdateRequestNewPassword(passusers.passusers_id);
            Assert.That(userspassmodel.PassUsersExtra.Count(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.RequestNewPasswordKey), Is.EqualTo(1));
            userspassmodel.PassUsersExtra.UpdateRequestNewPasswordToken(passusers.passusers_id);
            Assert.That(userspassmodel.PassUsersExtra.Count(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.RequestNewPasswordKey), Is.EqualTo(0));
            Assert.That(userspassmodel.PassUsersExtra.Count(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.RequestNewPasswordTokenKey), Is.EqualTo(1));
            userspassmodel.PassUsersExtra.UpdateRequestNewPasswordToken(passusers.passusers_id);
            Assert.That(userspassmodel.PassUsersExtra.Count(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.RequestNewPasswordTokenKey), Is.EqualTo(1));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void PassUsersExtra_UpdateNumWrongLogin()
        {
            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUsersPassPassword.HashPassword(GetRandomString(8));

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_name = passusers_name;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            userspassmodel.PassUsersExtra.UpdateNumWrongLogin(passusers.passusers_id, "asd");
            Assert.That(userspassmodel.PassUsersExtra.Count(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.NumWrongLoginKey), Is.EqualTo(0));
            userspassmodel.PassUsersExtra.UpdateNumWrongLogin(passusers.passusers_id, "1");
            Assert.That(userspassmodel.PassUsersExtra.Count(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.NumWrongLoginKey), Is.EqualTo(1));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void PassUsersExtra_Purge1()
        {
            ugp_passusersextra passusersextra = null;

            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUsersPassPassword.HashPassword(GetRandomString(8));

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_name = passusers_name;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            passusersextra = new ugp_passusersextra();
            passusersextra.passusers_id = passusers.passusers_id;
            passusersextra.passusersextra_key = ABUserPassExtraKeys.RequestNewPasswordKey;
            passusersextra.passusersextra_value = "1";
            passusersextra.passusersextra_datetime = DateTime.Now.AddDays(ABUserPassExtraKeys.RequestNewPasswordPurgeDays - 1);
            userspassmodel.PassUsersExtra.Add(passusersextra);
            userspassmodel.PassUsersExtra.Purge();
            Assert.That(userspassmodel.PassUsersExtra.Count(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.RequestNewPasswordKey), Is.EqualTo(0));

            passusersextra = new ugp_passusersextra();
            passusersextra.passusers_id = passusers.passusers_id;
            passusersextra.passusersextra_key = ABUserPassExtraKeys.RequestNewPasswordKey;
            passusersextra.passusersextra_value = "1";
            passusersextra.passusersextra_datetime = DateTime.Now.AddDays(ABUserPassExtraKeys.RequestNewPasswordPurgeDays + 1);
            userspassmodel.PassUsersExtra.Add(passusersextra);
            userspassmodel.PassUsersExtra.Purge();
            Assert.That(userspassmodel.PassUsersExtra.Count(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.RequestNewPasswordKey), Is.EqualTo(1));

            passusersextra = new ugp_passusersextra();
            passusersextra.passusers_id = passusers.passusers_id;
            passusersextra.passusersextra_key = ABUserPassExtraKeys.RequestNewPasswordTokenKey;
            passusersextra.passusersextra_value = "1";
            passusersextra.passusersextra_datetime = DateTime.Now.AddDays(ABUserPassExtraKeys.RequestNewPasswordTokenPurgeDays - 1);
            userspassmodel.PassUsersExtra.Add(passusersextra);
            userspassmodel.PassUsersExtra.Purge();
            Assert.That(userspassmodel.PassUsersExtra.Count(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.RequestNewPasswordTokenKey), Is.EqualTo(0));

            userspassmodel.PassUsersExtra.Remove(userspassmodel.PassUsersExtra.List(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.ChangePasswordAtFirstLoginKey).ToArray());
            passusersextra = new ugp_passusersextra();
            passusersextra.passusers_id = passusers.passusers_id;
            passusersextra.passusersextra_key = ABUserPassExtraKeys.ChangePasswordAtFirstLoginKey;
            passusersextra.passusersextra_value = "1";
            passusersextra.passusersextra_datetime = DateTime.Now.AddDays(ABUserPassExtraKeys.ChangePasswordAtFirstLoginPurgeDays - 1);
            userspassmodel.PassUsersExtra.Add(passusersextra);
            Assert.That(userspassmodel.PassUsers.Find(passusers.passusers_id).passusers_notes, Is.EqualTo(null));
            userspassmodel.PassUsersExtra.Purge();
            Assert.That(userspassmodel.PassUsersExtra.Count(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.ChangePasswordAtFirstLoginKey), Is.EqualTo(0));
            Assert.That(userspassmodel.PassUsers.Find(passusers.passusers_id).passusers_notes, Is.Not.EqualTo(null));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void PassUsersExtra_UpdateAddUserConfirmToWait()
        {
            ugp_passusersextra passusersextra = null;

            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUsersPassPassword.HashPassword(GetRandomString(8));

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_name = passusers_name;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            passusersextra = new ugp_passusersextra();
            passusersextra.passusers_id = passusers.passusers_id;
            passusersextra.passusersextra_key = ABUserPassExtraKeys.AddUserConfirmKey;
            passusersextra.passusersextra_value = "1";
            passusersextra.passusersextra_datetime = DateTime.Now;
            userspassmodel.PassUsersExtra.Add(passusersextra);

            userspassmodel.PassUsersExtra.UpdateAddUserConfirmToWait(passusers.passusers_id);

            Assert.That(userspassmodel.PassUsersExtra.Count(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.AddUserConfirmKey), Is.EqualTo(0));
            Assert.That(userspassmodel.PassUsersExtra.Count(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.AddUserConfirmWaitKey), Is.EqualTo(1));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }
    }
}
