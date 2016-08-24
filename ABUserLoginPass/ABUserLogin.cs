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

        public void Login(ref string[] errors, params object[] values)
        {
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
            }
            else
            {
                LogoutUser();
            }

            formLogin.Dispose();
        }

        public void Logout()
        {
            LogoutUser();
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

        private string _connectionString = "";
        private ABUserLoginPass userloginpass = null;

        /// <summary>
        /// Userlogin costructor
        /// </summary>
        /// <param name="args"></param>
        public ABUserLogin(params object[] args)
        {
            LogoutUser();

            this._connectionString = args[0].ToString();
            userloginpass = new ABUserLoginPass(this._connectionString);
        }

        private void LogoutUser()
        {
            Id = -1;
            Username = null;
            Displayname = null;
            LogUsername = null;
            IsLogin = false;
        }
    }

}
