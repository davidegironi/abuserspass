#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.UsersPass.Model.Helpers;
using System;
using System.Linq;
using System.Web.Script.Serialization;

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

            LoginParams loginParams = null;
            try
            {
                loginParams = new JavaScriptSerializer().Deserialize<LoginParams>(request);
            }
            catch
            {
                errors = errors.Concat(new string[] { "Invalid request." }).ToArray();
                return ret;
            }
            if (loginParams == null)
            {
                errors = errors.Concat(new string[] { "Invalid request." }).ToArray();
                return ret;
            }

            if (String.IsNullOrEmpty(loginParams.username))
            {
                errors = errors.Concat(new string[] { "Username can not be empty." }).ToArray();
            }
            else if (String.IsNullOrEmpty(loginParams.password))
            {
                errors = errors.Concat(new string[] { "Password can not be empty." }).ToArray();
            }
            else
            {
                if (!_userloginpass.UserExists(loginParams.username))
                {
                    errors = errors.Concat(new string[] { String.Format("User {0} does not exists.", loginParams.username) }).ToArray();
                }
                else
                {
                    if (!_userloginpass.IsUserEnabled(loginParams.username))
                    {
                        errors = errors.Concat(new string[] { String.Format("User {0} is disabled.", loginParams.username) }).ToArray();
                    }
                    else
                    {
                        if (!_userloginpass.Login(loginParams.username, loginParams.password))
                        {
                            int numWrongLogin = _userloginpass.GetNumWrongLogin(loginParams.username);
                            if (numWrongLogin != -1)
                            {
                                errors = errors.Concat(new string[] { String.Format("Failed login. You have {0} attempts remaining before user account will be disabled.", ABUserLoginPass.MaxNumWrongLogin - numWrongLogin) }).ToArray();
                            }
                            else
                            {
                                errors = errors.Concat(new string[] { "Can not login." }).ToArray();
                            }
                        }
                        else
                        {
                            Id = _userloginpass.GetUserId(loginParams.username);
                            Username = _userloginpass.GetUsername(loginParams.username);
                            Displayname = _userloginpass.GetName(loginParams.username);
                            LogUsername = _userloginpass.GetUsername(loginParams.username);
                            IsLogin = true;

                            ret = true;
                        }
                    }
                }
            }

            if (!IsLogin)
            {
                LogoutUser();
                ret = false;
            }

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
            get { return _canSignUp; }
        }

        public bool SignUp(string request, ref string[] messages, ref string[] errors)
        {
            bool ret = false;

            messages = new string[] { };
            errors = new string[] { };

            if (!_canSignUp)
                return false;

            SignUpParams signUpParams = null;
            try
            {
                signUpParams = new JavaScriptSerializer().Deserialize<SignUpParams>(request);
            }
            catch
            {
                errors = errors.Concat(new string[] { "Invalid request." }).ToArray();
                return ret;
            }
            if (signUpParams == null)
            {
                errors = errors.Concat(new string[] { "Invalid request." }).ToArray();
                return ret;
            }

            if (String.IsNullOrEmpty(signUpParams.username))
            {
                errors = errors.Concat(new string[] { "Username can not be empty." }).ToArray();
            }
            else
            {
                string[] errorst = new string[] { };
                if (!_userloginpass.SignUp(signUpParams.username, signUpParams.email, signUpParams.name, signUpParams.password, signUpParams.passwordRepeat, signUpParams.confirmToken, _confimSignUp, ref errorst))
                {
                    if (errorst != null && errorst.Count() > 0)
                        errors = errors.Concat(errorst).ToArray();
                    else
                        errors = errors.Concat(new string[] { "Unknown errors happened adding this account." }).ToArray();
                }
                else
                {
                    if (_confimSignUp)
                    {
                        if (String.IsNullOrEmpty(signUpParams.confirmToken))
                            messages = messages.Concat(new string[] { "Account successfully created. You should receive an email which will contains the Confirm Token needed to activate your account. If this does not happens in a few minutes, please contact your system administrator." }).ToArray();
                        else
                            messages = messages.Concat(new string[] { "Account successfully enabled." }).ToArray();
                    }
                    else
                        messages = messages.Concat(new string[] { "Account successfully created." }).ToArray();

                    ret = true;
                }
            }

            return ret;
        }

        public bool CanSignOut
        {
            get { return _canSignOut; }
        }

        public bool SignOut(string request, ref string[] messages, ref string[] errors)
        {
            bool ret = false;

            messages = new string[] { };
            errors = new string[] { };

            if (!_canSignOut)
                return false;

            SignOutParams signOutParams = null;
            try
            {
                signOutParams = new JavaScriptSerializer().Deserialize<SignOutParams>(request);
            }
            catch
            {
                errors = errors.Concat(new string[] { "Invalid request." }).ToArray();
                return ret;
            }
            if (signOutParams == null)
            {
                errors = errors.Concat(new string[] { "Invalid request." }).ToArray();
                return ret;
            }

            if (String.IsNullOrEmpty(signOutParams.username))
            {
                errors = errors.Concat(new string[] { "Username can not be empty." }).ToArray();
            }
            else if (String.IsNullOrEmpty(signOutParams.password))
            {
                errors = errors.Concat(new string[] { "Password can not be empty." }).ToArray();
            }
            else
            {
                if (!_userloginpass.UserExists(signOutParams.username))
                {
                    errors = errors.Concat(new string[] { String.Format("User {0} does not exists.", signOutParams.username) }).ToArray();
                }
                else
                {
                    string[] errorst = new string[] { };
                    if (!_userloginpass.SignOut(signOutParams.username, ref errorst))
                    {
                        if (errorst != null && errorst.Count() > 0)
                            errors = errors.Concat(errorst).ToArray();
                        else
                            errors = errors.Concat(new string[] { "Unknown errors happened marking the account to be removed." }).ToArray();
                    }
                    else
                    {
                        messages = messages.Concat(new string[] { String.Format("User {0} marked to be removed, it will be removed within 24 hours.", signOutParams.username) }).ToArray();
                        ret = true;
                    }
                }
            }

            return ret;
        }

        public bool CanChangeParameter(string request)
        {
            ChangeParameterParams changeParameterParams = null;
            try
            {
                changeParameterParams = new JavaScriptSerializer().Deserialize<ChangeParameterParams>(request);
            }
            catch
            { }

            if (changeParameterParams != null)
            {
                if (changeParameterParams.parameterKey.Trim() == ABUserPassExtraKeys.ChangePasswordKey)
                    return true;
            }

            return false;
        }

        public bool ChangeParameter(string request, ref string[] messages, ref string[] errors)
        {
            bool ret = false;

            messages = new string[] { };
            errors = new string[] { };

            ChangeParameterParams changeParameterParams = null;
            try
            {
                changeParameterParams = new JavaScriptSerializer().Deserialize<ChangeParameterParams>(request);
            }
            catch
            {
                errors = errors.Concat(new string[] { "Invalid request." }).ToArray();
                return ret;
            }
            if (changeParameterParams == null)
            {
                errors = errors.Concat(new string[] { "Invalid request." }).ToArray();
                return ret;
            }

            if (String.IsNullOrEmpty(changeParameterParams.parameterKey))
            {
                errors = errors.Concat(new string[] { "A parameter key must be specified." }).ToArray();
                return ret;
            }

            if (changeParameterParams.parameterKey.Trim() != ABUserPassExtraKeys.ChangePasswordKey)
            {
                errors = errors.Concat(new string[] { String.Format("Can not change {0}.", changeParameterParams.parameterKey) }).ToArray();
                return ret;
            }

            if (changeParameterParams.parameterKey.Trim() == ABUserPassExtraKeys.ChangePasswordKey)
            {
                if (!IsLogin && CheckIsLoginOnMethods)
                {
                    errors = errors.Concat(new string[] { "Must be login to change the password." }).ToArray();
                }
                else
                {
                    if (String.IsNullOrEmpty(changeParameterParams.currentPassword))
                    {
                        errors = errors.Concat(new string[] { "Current password can not be empty." }).ToArray();
                    }
                    else if (String.IsNullOrEmpty(changeParameterParams.newPassword))
                    {
                        errors = errors.Concat(new string[] { "New password can not be empty." }).ToArray();
                    }
                    else if (String.IsNullOrEmpty(changeParameterParams.newPasswordRepeat))
                    {
                        errors = errors.Concat(new string[] { "Repeat password can not be empty." }).ToArray();
                    }
                    else
                    {
                        string[] errorst = new string[] { };
                        if (!_userloginpass.ChangePassword(changeParameterParams.username, changeParameterParams.currentPassword, changeParameterParams.newPassword, changeParameterParams.newPasswordRepeat, ref errorst))
                        {
                            if (errorst != null && errorst.Count() > 0)
                                errors = errors.Concat(errorst).ToArray();
                            else
                                errors = errors.Concat(new string[] { "Unknown errors happened changing password." }).ToArray();
                        }
                        else
                        {
                            messages = messages.Concat(new string[] { "Password successfully changed." }).ToArray();
                            ret = true;
                        }

                    }
                }
            }

            return ret;
        }

        public bool CanRestoreParameter(string request)
        {
            RestoreParameterParams restoreParameterParams = null;
            try
            {
                restoreParameterParams = new JavaScriptSerializer().Deserialize<RestoreParameterParams>(request);
            }
            catch
            { }

            if (restoreParameterParams != null)
            {
                if (restoreParameterParams.parameterKey.Trim() == ABUserPassExtraKeys.RequestNewPasswordKey)
                    return true;
            }

            return false;
        }

        public bool RestoreParameter(string request, ref string[] messages, ref string[] errors)
        {
            bool ret = false;

            messages = new string[] { };
            errors = new string[] { };

            RestoreParameterParams restoreParameterParams = null;
            try
            {
                restoreParameterParams = new JavaScriptSerializer().Deserialize<RestoreParameterParams>(request);
            }
            catch
            {
                errors = errors.Concat(new string[] { "Invalid request." }).ToArray();
                return ret;
            }
            if (restoreParameterParams == null)
            {
                errors = errors.Concat(new string[] { "Invalid request." }).ToArray();
                return ret;
            }

            if (String.IsNullOrEmpty(restoreParameterParams.parameterKey))
            {
                errors = errors.Concat(new string[] { "A parameter key must be specified." }).ToArray();
                return ret;
            }

            if (restoreParameterParams.parameterKey != ABUserPassExtraKeys.RequestNewPasswordKey)
            {
                errors = errors.Concat(new string[] { String.Format("Can not restore {0}.", restoreParameterParams.parameterKey) }).ToArray();
                return ret;
            }

            if (restoreParameterParams.parameterKey.Trim() == ABUserPassExtraKeys.RequestNewPasswordKey)
            {
                if (IsLogin && CheckIsLoginOnMethods)
                {
                    errors = errors.Concat(new string[] { "Login user can not request a new password." }).ToArray();
                }
                else
                {
                    if (String.IsNullOrEmpty(restoreParameterParams.confirmToken))
                    {
                        if (String.IsNullOrEmpty(restoreParameterParams.username))
                        {
                            errors = errors.Concat(new string[] { "Username can not be empty." }).ToArray();
                        }
                        else
                        {
                            if (!_userloginpass.UserExists(restoreParameterParams.username))
                            {
                                errors = errors.Concat(new string[] { String.Format("User {0} does not exists.", restoreParameterParams.username) }).ToArray();
                            }
                            else
                            {
                                if (!_userloginpass.IsUserEnabled(restoreParameterParams.username))
                                {
                                    errors = errors.Concat(new string[] { String.Format("User {0} is disabled.", restoreParameterParams.username) }).ToArray();
                                }
                                else
                                {
                                    if (!_userloginpass.RequestNewPassword(restoreParameterParams.username))
                                    {
                                        errors = errors.Concat(new string[] { "Error happens. Please contact your system administrator to request a new password." }).ToArray();
                                    }
                                    else
                                    {
                                        messages = messages.Concat(new string[] { "Request sucessfully set. You should receive an email which will contains the Change Token needed to set a new password. If this does not happens in a few minutes, please contact your system administrator." }).ToArray();
                                        ret = true;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        if (String.IsNullOrEmpty(restoreParameterParams.username))
                        {
                            errors = errors.Concat(new string[] { "Username can not be empty." }).ToArray();
                        }
                        else if (String.IsNullOrEmpty(restoreParameterParams.confirmToken))
                        {
                            errors = errors.Concat(new string[] { "Change token can not be empty." }).ToArray();
                        }
                        else if (String.IsNullOrEmpty(restoreParameterParams.newPassword))
                        {
                            errors = errors.Concat(new string[] { "New password can not be empty." }).ToArray();
                        }
                        else if (String.IsNullOrEmpty(restoreParameterParams.newPasswordRepeat))
                        {
                            errors = errors.Concat(new string[] { "Repeat password can not be empty." }).ToArray();
                        }
                        else
                        {
                            if (!_userloginpass.UserExists(restoreParameterParams.username))
                            {
                                errors = errors.Concat(new string[] { String.Format("User {0} does not exists.", restoreParameterParams.username) }).ToArray();
                            }
                            else
                            {
                                if (!_userloginpass.IsUserEnabled(restoreParameterParams.username))
                                {
                                    errors = errors.Concat(new string[] { String.Format("User {0} is disabled.", restoreParameterParams.username) }).ToArray();
                                }
                                else
                                {
                                    string[] errorst = new string[] { };
                                    if (!_userloginpass.ChangePasswordFromRequest(restoreParameterParams.username, restoreParameterParams.confirmToken, restoreParameterParams.newPassword, restoreParameterParams.newPasswordRepeat, ref errorst))
                                    {
                                        if (errorst != null && errorst.Count() > 0)
                                            errors = errors.Concat(errorst).ToArray();
                                        else
                                            errors = errors.Concat(new string[] { "Unknown errors happened changing password." }).ToArray();
                                    }
                                    else
                                    {
                                        messages = messages.Concat(new string[] { "Password successfully changed." }).ToArray();
                                        ret = true;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return ret;
        }

        public void ShowUserInfoForm()
        { }

        public bool IsPermissionsEnabled
        {
            get { return true; }
        }

        #endregion

        /// <summary>
        /// User login pass helper
        /// </summary>
        private ABUserLoginPass _userloginpass = null;

        /// <summary>
        /// Login parameters
        /// </summary>
        public class LoginParams
        {
            public string username = "";
            public string password = "";
        }

        /// <summary>
        /// ChangeParameter parameters
        /// </summary>
        public class ChangeParameterParams
        {
            public string parameterKey = "";
            public string username = "";
            public string currentPassword = "";
            public string newPassword = "";
            public string newPasswordRepeat = "";
        }

        /// <summary>
        /// RestoreParameter parameters
        /// </summary>
        public class RestoreParameterParams
        {
            public string parameterKey = "";
            public string username = "";
            public string newPassword = "";
            public string newPasswordRepeat = "";
            public string confirmToken = "";
        }

        /// <summary>
        /// SignUp parameters
        /// </summary>
        public class SignUpParams
        {
            public string username = "";
            public string password = "";
            public string passwordRepeat = "";
            public string name = "";
            public string email = "";
            public string confirmToken = "";
        }

        /// <summary>
        /// SignOut parameters
        /// </summary>
        public class SignOutParams
        {
            public string username = "";
            public string password = "";
        }

        /// <summary>
        /// Set if IsLogin is checked on methods
        /// </summary>
        private bool CheckIsLoginOnMethods = false;

        /// <summary>
        /// Set if the sign up is enabled
        /// </summary>
        private bool _canSignUp = true;

        /// <summary>
        /// Set if the sign out is enabled
        /// </summary>
        private bool _canSignOut = true;

        /// <summary>
        /// Set if the sign up need confirmation
        /// </summary>
        private bool _confimSignUp = true;

        /// <summary>
        /// Userlogin costructor
        /// </summary>
        /// <param name="args"></param>
        public ABUserLogin(params object[] args)
        {
            LogoutUser();

            //load parameters
            string connectionString = args[0].ToString();
            string connectionStringUGP = args[1].ToString();
            try
            {
                _canSignUp = Convert.ToBoolean(args[2].ToString());
            }
            catch { }
            try
            {
                _canSignOut = Convert.ToBoolean(args[3].ToString());
            }
            catch { }
            try
            {
                _confimSignUp = Convert.ToBoolean(args[4].ToString());
            }
            catch { }

            //load helper classes
            _userloginpass = new ABUserLoginPass(connectionString, connectionStringUGP);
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
