using AB.UsersGroups.Model;
using AB.UsersPass.Model;
using NUnit.Framework;
using System;
using System.Configuration;

namespace AB.UserLogin.Test
{
    [TestFixture]
    public partial class ABUserLoginPassTest
    {
        ABUsersPassModel userspassmodel = null;
        ABUsersGroupsModel usersgroupsmodel = null;
        ABUserLoginPass userloginpass = null;

        public ABUserLoginPassTest()
        {
            userloginpass = new ABUserLoginPass(ConfigurationManager.AppSettings["userLoginArgs1"], ConfigurationManager.AppSettings["userLoginArgs2"]);
            userspassmodel = new ABUsersPassModel(true);
            usersgroupsmodel = new ABUsersGroupsModel(true);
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
