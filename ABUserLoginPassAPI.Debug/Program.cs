extern alias UserLoginCore;

using AB.UsersPass.Model;
#if NETFRAMEWORK
using AB.UsersPass.Model.Entity;
#else
using AB.UsersPass.Model.Entity.Models;
#endif
using System;
using System.Configuration;
using System.Linq;
#if NETFRAMEWORK
using System.Web.Script.Serialization;
#else
using System.Text.Json;
#endif

namespace AB.UserLogin.Test
{
    class Program
    {
        static void Main(string[] args)
        {
            //Load UserLogin
            string assemblyPath = ConfigurationManager.AppSettings["userLoginPath"];
            object[] assemblyArgs = ConfigurationManager.AppSettings.AllKeys.Where(key => key.StartsWith("userLoginArgs")).Select(key => ConfigurationManager.AppSettings[key]).ToArray();
            IABUserLogin userLogin = ABUserLoginInstantiator.CreateUserLoginInstance(assemblyPath, assemblyArgs);

            ABUsersPassModel userspassmodel = new ABUsersPassModel(true);

            string plainpassword = "123456Aa";

            string passusers_username = GetRandomString(8);
            string passusers_name = passusers_username;
            string passusers_passhash = UserLoginCore::AB.UserLogin.ABUserLoginPass.HashPassword(plainpassword);

            ugp_passusers passusers = new ugp_passusers();
            passusers.passusers_username = passusers_username;
            passusers.passusers_email = "davide.gironi@tiscali.it";
            passusers.passusers_name = passusers_name;
            passusers.passusers_enabled = true;
            passusers.passusers_passhash = passusers_passhash;
            userspassmodel.PassUsers.Add(passusers);

            Console.WriteLine("Username:    " + passusers_username);
            Console.WriteLine("Password:    " + plainpassword);

            string[] errors = new string[] { };
            userLogin.Login(null, ref errors);
            Console.WriteLine("IsLogin:     " + userLogin.IsLogin);

            //add username and password
#if NETFRAMEWORK
            userLogin.Login(new JavaScriptSerializer().Serialize(new ABUserLogin.LoginParams() { username = passusers_username, password = plainpassword }), ref errors);
#else
            userLogin.Login(JsonSerializer.Serialize(new ABUserLogin.LoginParams() { username = passusers_username, password = plainpassword }), ref errors);
#endif

            Console.WriteLine("CanLogout:   " + userLogin.CanLogout);
            Console.WriteLine("CanLogout:   " + userLogin.CanLogout);

            Console.WriteLine("IsLogin:     " + userLogin.IsLogin);
            Console.WriteLine("CanLogout:   " + userLogin.CanLogout);

            Console.WriteLine("Id:          " + userLogin.Id);
            Console.WriteLine("Username:    " + userLogin.Username);
            Console.WriteLine("Displayname: " + userLogin.Displayname);
            Console.WriteLine("LogUsername: " + userLogin.LogUsername);

            userLogin.ShowUserInfoForm();

            Console.ReadKey();

            userspassmodel.PassUsers.RemoveWithUser(passusers);
        }

        private static string GetRandomString(int length)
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
