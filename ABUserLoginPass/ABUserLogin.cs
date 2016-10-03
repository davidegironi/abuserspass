#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Windows.Forms;

namespace AB.UserLogin
{
    public class ABUserLogin : IABUserLogin
    {

        #region IABUserLogin Members

        public int Id
        {
            get;
            protected set;
        }

        public string Username
        {
            get;
            protected set;
        }

        public string Displayname
        {
            get;
            protected set;
        }

        public string LogUsername
        {
            get;
            protected set;
        }

        public bool CanLogin
        {
            get
            {
                return true;
            }
        }

        public bool Login(string request, ref string[] errors)
        {
            bool ret = false;

            errors = new string[] { };

            FormLogin formLogin = new FormLogin(userloginpass);
            DialogResult formLoginResult = formLogin.ShowDialog();

            if (formLoginResult == DialogResult.OK)
            {
                Id = formLogin.id;
                Username = formLogin.username;
                Displayname = formLogin.displayname;
                LogUsername = formLogin.logUsername;
                IsLogin = true;

                ret = true;
            }
            else
            {
                LogoutUser();
            }

            formLogin.Dispose();

            return ret;
        }

        public bool IsLogin
        {
            get;
            protected set;
        }

        public bool CanLogout
        {
            get
            {
                return true;
            }
        }

        public bool Logout()
        {
            return LogoutUser();
        }

        public bool IsLogout
        {
            get
            {
                return !IsLogin;
            }
        }

        public bool CanSignUp
        {
            get { return false; }
        }

        public bool SignUp(string request, ref string[] messages, ref string[] errors)
        {
            messages = new string[] { };
            errors = new string[] { };
            return false;
        }

        public bool CanSignOut
        {
            get { return false; }
        }

        public bool SignOut(string request, ref string[] messages, ref string[] errors)
        {
            messages = new string[] { };
            errors = new string[] { };
            return false;
        }

        public bool CanChangeParameter(string request)
        {
            return false;
        }

        public bool ChangeParameter(string request, ref string[] messages, ref string[] errors)
        {
            messages = new string[] { };
            errors = new string[] { };
            return false;
        }

        public bool CanRestoreParameter(string request)
        {
            return false;
        }

        public bool RestoreParameter(string request, ref string[] messages, ref string[] errors)
        {
            messages = new string[] { };
            errors = new string[] { };
            return false;
        }

        public void ShowUserInfoForm()
        {
            if (IsLogin)
            {
                new FormUserInfo(userloginpass, Username, Displayname).ShowDialog();
            }
            else
            {
                MessageBox.Show("User not logged in.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public bool IsPermissionsEnabled
        {
            get { return true; }
        }

        #endregion

        /// <summary>
        /// Connection string
        /// </summary>
        private string _connectionString = "";

        /// <summary>
        /// User login pass helper
        /// </summary>
        private ABUserLoginPass userloginpass = null;

        /// <summary>
        /// Userlogin costructor
        /// </summary>
        /// <param name="args"></param>
        public ABUserLogin(params object[] args)
        {
            LogoutUser();

            this._connectionString = args[0].ToString();
            userloginpass = new ABUserLoginPass(this._connectionString, null);
        }

        /// <summary>
        /// Perform a logout
        /// </summary>
        /// <returns></returns>
        private bool LogoutUser()
        {
            Id = -1;
            Username = null;
            Displayname = null;
            LogUsername = null;
            IsLogin = false;

            return true;
        }
    }

}
