using System;
using System.Linq;
using AB.UsersGroups.Model;
using AB.UsersGroups.Model.Entity;
using AB.UsersPass.Model;
using AB.UsersPass.Model.Entity;
using AB.UsersPass.Model.Helpers;
using NUnit.Framework;

namespace AB.Data.Model.ExtCall.Test
{
    [TestFixture]
    public class ABUsersGroupsModelExtCall_UsersPassModelTest
    {
        ABUsersPassModel userspassmodel = null;
        ABUsersGroupsModel usersgroupsmodel = null;

        public ABUsersGroupsModelExtCall_UsersPassModelTest()
        {
            userspassmodel = new ABUsersPassModel(true);
            usersgroupsmodel = new ABUsersGroupsModel(true);
        }

        [Test]
        public void PassUsers_CanRemove1()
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
            userspassmodel.PassUsers.Add(passusers);

            ugp_users user = usersgroupsmodel.Users.List(r => r.users_id == passusers.users_id).FirstOrDefault();

            Assert.IsFalse(usersgroupsmodel.Users.CanRemove(user));

            userspassmodel.PassUsers.Remove(passusers);

            Assert.IsTrue(usersgroupsmodel.Users.CanRemove(user));

            usersgroupsmodel.Users.Remove(user);
        }

        private string GetRandomString(int length)
        {
            string ret = "";

            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            char[] stringT = new char[length];
            Random random = new Random((int)System.DateTime.Now.Ticks);
            for (int i = 0; i < stringT.Length; i++)
            {
                stringT[i] = chars[random.Next(chars.Length)];
            }
            ret = new String(stringT);

            return ret;
        }
    }
}
