using System;
using System.Linq;
using AB.UsersGroups.Model.Entity;
using AB.UsersPass.Model.Entity;
using AB.UsersPass.Model.Helpers;
using NUnit.Framework;

namespace AB.UsersPass.Model.Test
{
    [TestFixture]
    public partial class ABUsersPassModelTest
    {
        [Test]
        public void PassUsers_CanAdd1()
        {
            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUsersPassPassword.HashPassword(GetRandomString(8));

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_name = passusers_name;
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;

            Assert.IsTrue(userspassmodel.PassUsers.CanAdd(passusers));
        }

        [Test]
        public void PassUsers_CanAdd2()
        {
            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_name = passusers_name;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_enabled = true;
            //no password hash

            Assert.IsFalse(userspassmodel.PassUsers.CanAdd(passusers));
        }

        [Test]
        public void PassUsers_CanAdd3()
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

            Assert.IsFalse(userspassmodel.PassUsers.CanAdd(passusers)); //already added

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }
        
        [Test]
        public void PassUsers_Add1()
        {
            string passusers_username = GetRandomString(8);
            string passusers_name = GetRandomString(8);
            string passusers_passhash = ABUsersPassPassword.HashPassword(GetRandomString(8));

            ugp_users users = new ugp_users();
            users.users_username = passusers_username;
            users.users_displayname = passusers_name;
            usersgroupsmodel.Users.Add(users);

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_name = passusers_name;
            passusers.passusers_email = "test@test.com";
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            Assert.That(passusers.users_id, Is.EqualTo(users.users_id));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }
        
        [Test]
        public void PassUsers_CanRemoveWithUser1()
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

            ugp_usersextraattributes usersextraattributes = new ugp_usersextraattributes();
            usersextraattributes.users_id = passusers.users_id;
            usersextraattributes.usersextraattributes_key = "test";
            usersextraattributes.usersextraattributes_value = "test";
            usersgroupsmodel.UsersExtraAttributes.Add(usersextraattributes);

            Assert.IsFalse(userspassmodel.PassUsers.CanRemoveWithUser(passusers));

            usersgroupsmodel.UsersExtraAttributes.Remove(usersextraattributes);

            Assert.IsTrue(userspassmodel.PassUsers.CanRemoveWithUser(passusers));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void PassUsers_RemoveWithUser1()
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

            Assert.That(usersgroupsmodel.Users.List(r => r.users_username == passusers_username).Count, Is.EqualTo(1));
            Assert.That(userspassmodel.PassUsers.List(r => r.passusers_username == passusers_username).Count, Is.EqualTo(1));

            userspassmodel.PassUsers.RemoveWithUser(passusers);

            Assert.That(usersgroupsmodel.Users.List(r => r.users_username == passusers_username).Count, Is.EqualTo(0));
            Assert.That(userspassmodel.PassUsers.List(r => r.passusers_username == passusers_username).Count, Is.EqualTo(0));
        }

        [Test]
        public void PassUsers_CanRemove1()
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

            Assert.IsTrue(userspassmodel.PassUsers.CanRemove(passusers));

            userspassmodel.PassUsers.Remove(passusers);

            usersgroupsmodel.Users.Remove(usersgroupsmodel.Users.List(r => r.users_username == passusers_username).ToArray());
        }

        [Test]
        public void PassUsers_Remove1()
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

            Assert.That(usersgroupsmodel.Users.List(r => r.users_username == passusers_username).Count, Is.EqualTo(1));
            Assert.That(userspassmodel.PassUsers.List(r => r.passusers_username == passusers_username).Count, Is.EqualTo(1));

            userspassmodel.PassUsers.Remove(passusers);

            Assert.That(usersgroupsmodel.Users.List(r => r.users_username == passusers_username).Count, Is.EqualTo(1));
            Assert.That(userspassmodel.PassUsers.List(r => r.passusers_username == passusers_username).Count, Is.EqualTo(0));

            usersgroupsmodel.Users.Remove(usersgroupsmodel.Users.List(r => r.users_username == passusers_username).ToArray());
        }

        [Test]
        public void PassUsers_CanUpdate1()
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

            Assert.IsTrue(userspassmodel.PassUsers.CanUpdate(passusers));

            string passusers_username2 = GetRandomString(8);
            string passusers_name2 = GetRandomString(8);
            string passusers_passhash2 = ABUsersPassPassword.HashPassword(GetRandomString(8));

            ugp_passusers passusers2 = new ugp_passusers();
            passusers2.passusers_username = passusers_username2;
            passusers2.passusers_name = passusers_name2;
            passusers2.passusers_email = "test@test.com";
            passusers2.passusers_enabled = true;
            passusers2.passusers_passhash = passusers_passhash2;

            userspassmodel.PassUsers.Add(passusers2);

            passusers.passusers_username = passusers_username2;
            Assert.IsFalse(userspassmodel.PassUsers.CanUpdate(passusers));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
            userspassmodel.PassUsers.RemoveWithUser(passusers2);
        }

        [Test]
        public void PassUsers_CanUpdate2()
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

            passusers.passusers_username = GetRandomString(8);

            Assert.IsFalse(userspassmodel.PassUsers.CanUpdate(passusers));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        [Test]
        public void PassUsers_Update1()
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

            Assert.That(usersgroupsmodel.Users.List(r => r.users_id == passusers.users_id).FirstOrDefault().users_displayname, Is.EqualTo(passusers_name));

            string passusers_name2 = GetRandomString(8);
            passusers.passusers_name = passusers_name2;
            userspassmodel.PassUsers.Update(passusers);

            Assert.That(usersgroupsmodel.Users.List(r => r.users_id == passusers.users_id).FirstOrDefault().users_displayname, Is.EqualTo(passusers_name2));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }
        
        [Test]
        public void PassUsers_ChangePasswordAtFirstLoginOnAdd1()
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

            string passusers_username2 = GetRandomString(8);
            string passusers_name2 = GetRandomString(8);
            string passusers_passhash2 = ABUsersPassPassword.HashPassword(GetRandomString(8));

            ugp_passusers passusers2 = new ugp_passusers();
            passusers2.passusers_username = passusers_username2;
            passusers2.passusers_name = passusers_name2;
            passusers2.passusers_email = "test@test.com";
            passusers2.passusers_enabled = true;
            passusers2.passusers_passhash = passusers_passhash2;
            userspassmodel.PassUsers.Add(passusers2);

            Assert.That(userspassmodel.PassUsersExtra.List(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.ChangePasswordAtFirstLoginKey).Count, Is.EqualTo(1));
            Assert.That(userspassmodel.PassUsersExtra.List(r => r.passusers_id == passusers2.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.ChangePasswordAtFirstLoginKey).Count, Is.EqualTo(1));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
            userspassmodel.PassUsers.RemoveWithUser(passusers2);
        }

        [Test]
        public void PassUsers_ChangePasswordAtFirstLoginOnUpdate1()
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

            Assert.That(userspassmodel.PassUsersExtra.List(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.ChangePasswordAtFirstLoginKey).Count, Is.EqualTo(1));

            userspassmodel.PassUsersExtra.Remove(userspassmodel.PassUsersExtra.List(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.ChangePasswordAtFirstLoginKey).ToArray());

            Assert.That(userspassmodel.PassUsersExtra.List(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.ChangePasswordAtFirstLoginKey).Count, Is.EqualTo(0));

            passusers.passusers_name = GetRandomString(8);
            userspassmodel.PassUsers.Update(passusers);
            Assert.That(userspassmodel.PassUsersExtra.List(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.ChangePasswordAtFirstLoginKey).Count, Is.EqualTo(0));

            passusers.passusers_passhash = ABUsersPassPassword.HashPassword(GetRandomString(8));
            userspassmodel.PassUsers.Update(passusers);
            Assert.That(userspassmodel.PassUsersExtra.List(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.ChangePasswordAtFirstLoginKey).Count, Is.EqualTo(1));

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }
    }
}
