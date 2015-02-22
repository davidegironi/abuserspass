#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Linq;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using AB.UsersPass.Model.Helpers;

namespace AB.UserLogin
{
    public class ABUserLoginPass
    {
        /// <summary>
        /// private SqlConnection used by the instance
        /// </summary>
        private SqlConnection _sqlConnection = new SqlConnection();
        
        /// <summary>
        /// Build a UserLogin Pass
        /// </summary>
        public ABUserLoginPass()
        {
        }
        public ABUserLoginPass(SqlConnection sqlConnection)
        {
            _sqlConnection = sqlConnection;
        }
        public ABUserLoginPass(string sqlConnectionString)
        {
            _sqlConnection.ConnectionString = sqlConnectionString;
        }

        /// <summary>
        /// Set the max wrong login before disabling a user
        /// </summary>
        public const int MaxNumWrongLogin = 20;

        /// <summary>
        /// Length of the new password request token
        /// </summary>
        public const int NewPasswordTokenLength = 8;

        /// <summary>
        /// Pass user info
        /// </summary>
        private struct PassUser
        {
            public int id;
            public int userId;
            public string username;
            public string passhash;
            public string name;
            public string email;
            public bool enabled;
            public int numWrongLogin;
            public string lastLoginInfo;
            public bool changePasswordAtFirstLogin;
            public bool requestNewPassword;
            public string requestNewPasswordToken;
        }

        /// <summary>
        /// Check if a login is valid
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public static bool Login(SqlConnection sqlConnection, string username, string password)
        {
            bool ret = false;

            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                SetLastLoginInfo(sqlConnection, username);

                if (!((PassUser)passuser).enabled)
                    ret = false;
                else
                {
                    if (GetNumWrongLogin(sqlConnection, username) > MaxNumWrongLogin)
                        ret = false;
                    else
                    {
                        if (VerifyHashedPassword(password, ((PassUser)passuser).passhash))
                        {
                            ResetNumWrongLogin(sqlConnection, username);
                            ResetRequestNewPassword(sqlConnection, username);
                            ResetRequestNewPasswordToken(sqlConnection, username);
                            ret = true;
                        }
                        else
                        {
                            IncreaseNumWrongLogin(sqlConnection, username);
                            if (GetNumWrongLogin(sqlConnection, username) >= MaxNumWrongLogin)
                            {
                                SetEnabledUser(sqlConnection, username, false);
                            }
                        }
                    }
                }
            }

            return ret;
        }
        public bool Login(string username, string password)
        {
            return Login(_sqlConnection, username, password);
        }

        /// <summary>
        /// Change a user password
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <param name="currentPassword"></param>
        /// <param name="newPassword"></param>
        /// <returns></returns>
        public static bool ChangePassword(SqlConnection sqlConnection, string username, string currentPassword, string newPassword, string newPasswordRepeat, ref string[] errors)
        {
            bool ret = false;
            errors = new string[] { };
            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                if (!((PassUser)passuser).enabled)
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "User is disabled." }).ToArray();
                }

                if (Login(sqlConnection, username, currentPassword))
                {
                    if (ABUsersPassPassword.IsPasswordValid(newPassword, newPasswordRepeat, ref errors))
                    {
                        if (SetUserPassword(sqlConnection, username, ABUsersPassPassword.HashPassword(newPassword)))
                        {
                            ResetChangePasswordAtFirstLogin(sqlConnection, username);
                            ret = true;
                        }
                        else
                        {
                            ret = false;
                            errors = errors.Concat(new string[] { "Error setting user password." }).ToArray();
                        }
                    }
                }
                else
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Wrong password or login error." }).ToArray();
                }
            }
            else
            {
                ret = false;
                errors = errors.Concat(new string[] { "Can not find this user." }).ToArray();
            }

            return ret;
        }
        public bool ChangePassword(string username, string currentPassword, string newPassword, string newPasswordRepeat, ref string[] errors)
        {
            return ChangePassword(_sqlConnection, username, currentPassword, newPassword, newPasswordRepeat, ref errors);
        }

        /// <summary>
        /// Request a new password
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        public static bool RequestNewPassword(SqlConnection sqlConnection, string username)
        {
            bool ret = false;
            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                if (!((PassUser)passuser).enabled)
                    ret = false;

                ret = SetRequestNewPassword(sqlConnection, username);
            }

            return ret;
        }
        public bool RequestNewPassword(string username)
        {
            return RequestNewPassword(_sqlConnection, username);
        }

        /// <summary>
        /// Change a user password from a request new password
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <param name="currentPassword"></param>
        /// <param name="newPassword"></param>
        /// <returns></returns>
        public static bool ChangePasswordFromRequest(SqlConnection sqlConnection, string username, string requestToken, string newPassword, string newPasswordRepeat, ref string[] errors)
        {
            bool ret = false;
            errors = new string[] { };
            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                if (!((PassUser)passuser).enabled)
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "User is disabled." }).ToArray();
                }

                if (((PassUser)passuser).requestNewPasswordToken == requestToken)
                {
                    if (ABUsersPassPassword.IsPasswordValid(newPassword, newPasswordRepeat, ref errors))
                    {
                        if (SetUserPassword(sqlConnection, username, ABUsersPassPassword.HashPassword(newPassword)))
                        {
                            ResetChangePasswordAtFirstLogin(sqlConnection, username);
                            ResetRequestNewPassword(sqlConnection, username);
                            ResetRequestNewPasswordToken(sqlConnection, username);
                            ret = true;
                        }
                        else
                        {
                            ret = false;
                            errors = errors.Concat(new string[] { "Error setting user password." }).ToArray();
                        }
                    }
                }
                else
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Token does not match." }).ToArray();
                }
            }
            else
            {
                ret = false;
                errors = errors.Concat(new string[] { "Can not find this user." }).ToArray();
            }

            return ret;
        }
        public bool ChangePasswordFromRequest(string username, string requestToken, string newPassword, string newPasswordRepeat, ref string[] errors)
        {
            return ChangePasswordFromRequest(_sqlConnection, username, requestToken, newPassword, newPasswordRepeat, ref errors);
        }
        
        /// <summary>
        /// Check a username exists
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        public static bool UserExists(SqlConnection sqlConnection, string username)
        {
            bool ret = false;
            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                ret = true;
            }
            return ret;
        }
        public bool UserExists(string username)
        {
            return UserExists(_sqlConnection, username);
        }

        /// <summary>
        /// Check if a user is enabled
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        public static bool IsUserEnabled(SqlConnection sqlConnection, string username)
        {
            bool ret = false;
            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                ret = ((PassUser)passuser).enabled;
            }
            return ret;
        }
        public bool IsUserEnabled(string username)
        {
            return IsUserEnabled(_sqlConnection, username);
        }

        /// <summary>
        /// Get the user id
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        public static int GetId(SqlConnection sqlConnection, string username)
        {
            int ret = -1;
            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                ret = ((PassUser)passuser).id;
            }
            return ret;
        }
        public int GetId(string username)
        {
            return GetId(_sqlConnection, username);
        }

        /// <summary>
        /// Get the user id
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        public static int GetUserId(SqlConnection sqlConnection, string username)
        {
            int ret = -1;
            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                ret = ((PassUser)passuser).userId;
            }
            return ret;
        }
        public int GetUserId(string username)
        {
            return GetUserId(_sqlConnection, username);
        }

        /// <summary>
        /// Get the user username
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        public static string GetUsername(SqlConnection sqlConnection, string username)
        {
            string ret = "";
            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                ret = ((PassUser)passuser).username;
            }
            return ret;
        }
        public string GetUsername(string username)
        {
            return GetUsername(_sqlConnection, username);
        }

        /// <summary>
        /// Get the user name
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        public static string GetName(SqlConnection sqlConnection, string username)
        {
            string ret = "";
            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                ret = ((PassUser)passuser).name;
            }
            return ret;
        }
        public string GetName(string username)
        {
            return GetName(_sqlConnection, username);
        }

        /// <summary>
        /// Get the user email
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        public static string GetEmail(SqlConnection sqlConnection, string username)
        {
            string ret = "";
            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                ret = ((PassUser)passuser).email;
            }
            return ret;
        }
        public string GetEmail(string username)
        {
            return GetEmail(_sqlConnection, username);
        }

        /// <summary>
        /// Get number of wrong login
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        public static int GetNumWrongLogin(SqlConnection sqlConnection, string username)
        {
            int ret = -1;
            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                ret = ((PassUser)passuser).numWrongLogin;
            }
            return ret;
        }
        public int GetNumWrongLogin(string username)
        {
            return GetNumWrongLogin(_sqlConnection, username);
        }

        /// <summary>
        /// Get last login info
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        public static string GetLastLoginInfo(SqlConnection sqlConnection, string username)
        {
            string ret = "";
            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                ret = ((PassUser)passuser).lastLoginInfo;
            }
            return ret;
        }
        public string GetLastLoginInfo(string username)
        {
            return GetLastLoginInfo(_sqlConnection, username);
        }

        /// <summary>
        /// Get change password at first login
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        public static bool GetChangePasswordAtFirstLogin(SqlConnection sqlConnection, string username)
        {
            bool ret = false;
            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                ret = ((PassUser)passuser).changePasswordAtFirstLogin;
            }
            return ret;
        }
        public bool GetChangePasswordAtFirstLogin(string username)
        {
            return GetChangePasswordAtFirstLogin(_sqlConnection, username);
        }

        /// <summary>
        /// Get request new password
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        public static bool GetRequestNewPassword(SqlConnection sqlConnection, string username)
        {
            bool ret = false;
            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                ret = ((PassUser)passuser).requestNewPassword;
            }
            return ret;
        }
        public bool GetRequestNewPassword(string username)
        {
            return GetRequestNewPassword(_sqlConnection, username);
        }

        /// <summary>
        /// Get request new password token
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        public static string GetRequestNewPasswordToken(SqlConnection sqlConnection, string username)
        {
            string ret = "";
            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                ret = ((PassUser)passuser).requestNewPasswordToken;
            }
            return ret;
        }
        public string GetRequestNewPasswordToken(string username)
        {
            return GetRequestNewPasswordToken(_sqlConnection, username);
        }

        /// <summary>
        /// Increase number of wrong login
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        private static bool IncreaseNumWrongLogin(SqlConnection sqlConnection, string username)
        {
            bool ret = false;
            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                try
                {
                    bool hasNumWrongLogin = (LoadNumWrongLogin(sqlConnection, ((PassUser)passuser).id) != -1 ? true : false);

                    if (!hasNumWrongLogin)
                        ResetNumWrongLogin(sqlConnection, username);

                    SqlCommand sql_cm1 = null;
                    sql_cm1 = new SqlCommand();
                    sql_cm1.Connection = sqlConnection;
                    sql_cm1.CommandType = CommandType.Text;
                    sql_cm1.CommandText = @"UPDATE ugp_passusersextra SET passusersextra_value = @passusersextra_value WHERE passusers_id = @passusers_id AND passusersextra_key = @passusersextra_key";
                    if (!hasNumWrongLogin)
                        sql_cm1.Parameters.Add("@passusersextra_value", SqlDbType.VarChar).Value = "1";
                    else
                        sql_cm1.Parameters.Add("@passusersextra_value", SqlDbType.VarChar).Value = (((PassUser)passuser).numWrongLogin + 1).ToString();
                    sql_cm1.Parameters.Add("@passusers_id", SqlDbType.Int).Value = ((PassUser)passuser).id;
                    sql_cm1.Parameters.Add("@passusersextra_key", SqlDbType.Char, 4).Value = ABUserPassExtraKeys.NumWrongLoginKey;
                    sql_cm1.ExecuteNonQuery();
                    sql_cm1.Dispose();

                    ret = true;
                }
                catch { }
            }
            return ret;
        }
        private bool IncreaseNumWrongLogin(string username)
        {
            return IncreaseNumWrongLogin(_sqlConnection, username);
        }

        /// <summary>
        /// Reset number of wrong login
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        private static bool ResetNumWrongLogin(SqlConnection sqlConnection, string username)
        {
            bool ret = false;

            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                try
                {
                    bool hasNumWrongLogin = (LoadNumWrongLogin(sqlConnection, ((PassUser)passuser).id) != -1 ? true : false);

                    SqlCommand sql_cm1 = null;
                    sql_cm1 = new SqlCommand();
                    sql_cm1.Connection = sqlConnection;
                    sql_cm1.CommandType = CommandType.Text;
                    if (!hasNumWrongLogin)
                        sql_cm1.CommandText = @"
DELETE FROM ugp_passusersextra WHERE passusers_id = @passusers_id AND passusersextra_key = @passusersextra_key;
INSERT INTO ugp_passusersextra(passusersextra_value, passusers_id, passusersextra_key, passusersextra_datetime) VALUES(@passusersextra_value, @passusers_id, @passusersextra_key, GETDATE())";
                    else
                        sql_cm1.CommandText = @"UPDATE ugp_passusersextra SET passusersextra_value = @passusersextra_value, passusersextra_datetime = GETDATE() WHERE passusers_id = @passusers_id AND passusersextra_key = @passusersextra_key";
                    sql_cm1.Parameters.Add("@passusersextra_value", SqlDbType.VarChar).Value = "0";
                    sql_cm1.Parameters.Add("@passusers_id", SqlDbType.Int).Value = ((PassUser)passuser).id;
                    sql_cm1.Parameters.Add("@passusersextra_key", SqlDbType.Char, 4).Value = ABUserPassExtraKeys.NumWrongLoginKey;
                    sql_cm1.ExecuteNonQuery();
                    sql_cm1.Dispose();

                    ret = true;
                }
                catch { }
            }

            return ret;
        }
        private bool ResetNumWrongLogin(string username)
        {
            return ResetNumWrongLogin(_sqlConnection, username);
        }

        /// <summary>
        /// Disable or enable a user
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <param name="enabled"></param>
        /// <returns></returns>
        private static bool SetEnabledUser(SqlConnection sqlConnection, string username, bool enabled)
        {
            bool ret = false;

            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                try
                {
                    SqlCommand sql_cm1 = null;
                    sql_cm1 = new SqlCommand();
                    sql_cm1.Connection = sqlConnection;
                    sql_cm1.CommandType = CommandType.Text;
                    sql_cm1.CommandText = @"UPDATE ugp_passusers SET passusers_enabled = @passusers_enabled WHERE passusers_username = @passusers_username";
                    sql_cm1.Parameters.Add("@passusers_username", SqlDbType.VarChar, 64).Value = username;
                    sql_cm1.Parameters.Add("@passusers_enabled", SqlDbType.Bit).Value = enabled;
                    sql_cm1.ExecuteNonQuery();
                    sql_cm1.Dispose();

                    ret = true;
                }
                catch { }
            }
            return ret;
        }
        private bool SetEnabledUser(string username, bool enabled)
        {
            return SetEnabledUser(_sqlConnection, username, enabled);
        }

        /// <summary>
        /// Reset change password at first login
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        private static bool ResetChangePasswordAtFirstLogin(SqlConnection sqlConnection, string username)
        {        
            bool ret = false;

            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                try
                {
                    bool hasChangePasswordAtFirstLogin = LoadChangePasswordAtFirstLogin(sqlConnection, ((PassUser)passuser).id);
                    if (hasChangePasswordAtFirstLogin)
                    {
                        SqlCommand sql_cm1 = null;
                        sql_cm1 = new SqlCommand();
                        sql_cm1.Connection = sqlConnection;
                        sql_cm1.CommandType = CommandType.Text;
                        sql_cm1.CommandText = @"DELETE FROM ugp_passusersextra WHERE passusers_id = @passusers_id AND passusersextra_key = @passusersextra_key;";
                        sql_cm1.Parameters.Add("@passusers_id", SqlDbType.Int).Value = ((PassUser)passuser).id;
                        sql_cm1.Parameters.Add("@passusersextra_key", SqlDbType.Char, 4).Value = ABUserPassExtraKeys.ChangePasswordAtFirstLoginKey;
                        sql_cm1.ExecuteNonQuery();
                        sql_cm1.Dispose();
                    }

                    ret = true;
                }
                catch { }
            }

            return ret;
        }
        private bool ResetChangePasswordAtFirstLogin(string username)
        {
            return ResetChangePasswordAtFirstLogin(_sqlConnection, username);
        }

        /// <summary>
        /// Reset request new password
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        private static bool ResetRequestNewPassword(SqlConnection sqlConnection, string username)
        {
            bool ret = false;

            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                try
                {
                    bool hasRequestNewPasswordToken = (!String.IsNullOrEmpty(LoadRequestNewPasswordToken(sqlConnection, ((PassUser)passuser).id)) ? true : false);
                    if (hasRequestNewPasswordToken)
                    {
                        SqlCommand sql_cm1 = null;
                        sql_cm1 = new SqlCommand();
                        sql_cm1.Connection = sqlConnection;
                        sql_cm1.CommandType = CommandType.Text;
                        sql_cm1.CommandText = @"DELETE FROM ugp_passusersextra WHERE passusers_id = @passusers_id AND passusersextra_key = @passusersextra_key";
                        sql_cm1.Parameters.Add("@passusers_id", SqlDbType.Int).Value = ((PassUser)passuser).id;
                        sql_cm1.Parameters.Add("@passusersextra_key", SqlDbType.Char, 4).Value = ABUserPassExtraKeys.RequestNewPasswordKey;
                        sql_cm1.ExecuteNonQuery();
                        sql_cm1.Dispose();
                    }

                    ret = true;
                }
                catch { }
            }

            return ret;
        }
        private bool ResetRequestNewPassword(string username)
        {
            return ResetRequestNewPassword(_sqlConnection, username);
        }

        /// <summary>
        /// Reset request new password token
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        private static bool ResetRequestNewPasswordToken(SqlConnection sqlConnection, string username)
        {        
            bool ret = false;

            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                try
                {
                    bool hasRequestNewPasswordToken = (!String.IsNullOrEmpty(LoadRequestNewPasswordToken(sqlConnection, ((PassUser)passuser).id)) ? true : false);
                    if (hasRequestNewPasswordToken)
                    {
                        SqlCommand sql_cm1 = null;
                        sql_cm1 = new SqlCommand();
                        sql_cm1.Connection = sqlConnection;
                        sql_cm1.CommandType = CommandType.Text;
                        sql_cm1.CommandText = @"DELETE FROM ugp_passusersextra WHERE passusers_id = @passusers_id AND passusersextra_key = @passusersextra_key";
                        sql_cm1.Parameters.Add("@passusers_id", SqlDbType.Int).Value = ((PassUser)passuser).id;
                        sql_cm1.Parameters.Add("@passusersextra_key", SqlDbType.Char, 4).Value = ABUserPassExtraKeys.RequestNewPasswordTokenKey;
                        sql_cm1.ExecuteNonQuery();
                        sql_cm1.Dispose();
                    }

                    ret = true;
                }
                catch { }
            }

            return ret;
        }
        private bool ResetRequestNewPasswordToken(string username)
        {
            return ResetRequestNewPasswordToken(_sqlConnection, username);
        }
        
        /// <summary>
        /// Set a user password
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <param name="passhash"></param>
        /// <returns></returns>
        private static bool SetUserPassword(SqlConnection sqlConnection, string username, string passhash)
        {
            bool ret = false;

            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                try
                {
                    SqlCommand sql_cm1 = null;
                    sql_cm1 = new SqlCommand();
                    sql_cm1.Connection = sqlConnection;
                    sql_cm1.CommandType = CommandType.Text;
                    sql_cm1.CommandText = @"UPDATE ugp_passusers SET passusers_passhash = @passusers_passhash WHERE passusers_username = @passusers_username";
                    sql_cm1.Parameters.Add("@passusers_username", SqlDbType.VarChar, 64).Value = username;
                    sql_cm1.Parameters.Add("@passusers_passhash", SqlDbType.VarChar, 72).Value = passhash;
                    sql_cm1.ExecuteNonQuery();
                    sql_cm1.Dispose();
                    ret = true;
                }
                catch { }
            }

            return ret;
        }
        private bool SetUserPassword(string username, string passhash)
        {
            return SetUserPassword(_sqlConnection, username, passhash);
        }

        /// <summary>
        /// Set last login try info
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        private static bool SetLastLoginInfo(SqlConnection sqlConnection, string username)
        {
            bool ret = false;

            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                try
                {
                    bool hasLastLoginInfo = (!String.IsNullOrEmpty(LoadLastLoginInfo(sqlConnection, ((PassUser)passuser).id)) ? true : false);

                    string lastLoginInfo = GetCurrentLastLoginInfo();

                    SqlCommand sql_cm1 = null;
                    sql_cm1 = new SqlCommand();
                    sql_cm1.Connection = sqlConnection;
                    sql_cm1.CommandType = CommandType.Text;
                    if (!hasLastLoginInfo)
                        sql_cm1.CommandText = @"
DELETE FROM ugp_passusersextra WHERE passusers_id = @passusers_id AND passusersextra_key = @passusersextra_key;
INSERT INTO ugp_passusersextra(passusersextra_value, passusers_id, passusersextra_key, passusersextra_datetime) VALUES(@passusersextra_value, @passusers_id, @passusersextra_key, GETDATE())";
                    else
                        sql_cm1.CommandText = @"UPDATE ugp_passusersextra SET passusersextra_value = @passusersextra_value, passusersextra_datetime = GETDATE() WHERE passusers_id = @passusers_id AND passusersextra_key = @passusersextra_key";
                    sql_cm1.Parameters.Add("@passusersextra_value", SqlDbType.VarChar).Value = lastLoginInfo;
                    sql_cm1.Parameters.Add("@passusers_id", SqlDbType.Int).Value = ((PassUser)passuser).id;
                    sql_cm1.Parameters.Add("@passusersextra_key", SqlDbType.Char, 4).Value = ABUserPassExtraKeys.LastLoginInfoKey;
                    sql_cm1.ExecuteNonQuery();
                    sql_cm1.Dispose();

                    ret = true;
                }
                catch { }
            }

            return ret;
        }
        private bool SetLastLoginInfo(string username)
        {
            return SetLastLoginInfo(_sqlConnection, username);
        }

        /// <summary>
        /// Set request new password
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        private static bool SetRequestNewPassword(SqlConnection sqlConnection, string username)
        {
            bool ret = false;

            Nullable<PassUser> passuser = LoadPassUser(sqlConnection, username);
            if (passuser != null)
            {
                try
                {
                    bool hasRequestNewPassword = LoadRequestNewPassword(sqlConnection, ((PassUser)passuser).id);

                    string requestToken = GetRandomToken(NewPasswordTokenLength);

                    SqlCommand sql_cm1 = null;
                    sql_cm1 = new SqlCommand();
                    sql_cm1.Connection = sqlConnection;
                    sql_cm1.CommandType = CommandType.Text;
                    if (!hasRequestNewPassword)
                        sql_cm1.CommandText = @"
DELETE FROM ugp_passusersextra WHERE passusers_id = @passusers_id AND passusersextra_key = @passusersextra_key1;
DELETE FROM ugp_passusersextra WHERE passusers_id = @passusers_id AND passusersextra_key = @passusersextra_key2;
INSERT INTO ugp_passusersextra(passusersextra_value, passusers_id, passusersextra_key, passusersextra_datetime) VALUES(@passusersextra_value1, @passusers_id, @passusersextra_key1, GETDATE());
INSERT INTO ugp_passusersextra(passusersextra_value, passusers_id, passusersextra_key, passusersextra_datetime) VALUES(@passusersextra_value2, @passusers_id, @passusersextra_key2, GETDATE())";
                    else
                        sql_cm1.CommandText = @"
UPDATE ugp_passusersextra SET passusersextra_value = @passusersextra_value1, passusersextra_datetime = GETDATE() WHERE passusers_id = @passusers_id AND passusersextra_key = @passusersextra_key1;
UPDATE ugp_passusersextra SET passusersextra_value = @passusersextra_value2, passusersextra_datetime = GETDATE() WHERE passusers_id = @passusers_id AND passusersextra_key = @passusersextra_key2";
                    sql_cm1.Parameters.Add("@passusersextra_value1", SqlDbType.VarChar).Value = "1";
                    sql_cm1.Parameters.Add("@passusersextra_value2", SqlDbType.VarChar).Value = requestToken;
                    sql_cm1.Parameters.Add("@passusers_id", SqlDbType.Int).Value = ((PassUser)passuser).id;
                    sql_cm1.Parameters.Add("@passusersextra_key1", SqlDbType.Char, 4).Value = ABUserPassExtraKeys.RequestNewPasswordKey;
                    sql_cm1.Parameters.Add("@passusersextra_key2", SqlDbType.Char, 4).Value = ABUserPassExtraKeys.RequestNewPasswordTokenKey;
                    sql_cm1.ExecuteNonQuery();
                    sql_cm1.Dispose();

                    ret = true;
                }
                catch { }
            }

            return ret;
        }
        private bool SetRequestNewPassword(string username)
        {
            return SetRequestNewPassword(_sqlConnection, username);
        }
        
        /// <summary>
        /// Load a pass user
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        private static Nullable<PassUser> LoadPassUser(SqlConnection sqlConnection, string username)
        {
            Nullable<PassUser> ret = null;

            PassUser passuser = new PassUser();

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            int passusers_id = -1;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT passusers_id, users_id, passusers_username, passusers_passhash, passusers_name, passusers_email, passusers_enabled FROM ugp_passusers WHERE passusers_username = @passusers_username";
                sql_cm1.Parameters.Add("@passusers_username", SqlDbType.VarChar, 64).Value = username;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    passusers_id = sql_rd1.GetInt32(0);

                    passuser.id = passusers_id;
                    passuser.userId = sql_rd1.GetInt32(1);
                    passuser.username = sql_rd1.GetString(2);
                    passuser.passhash = sql_rd1.GetString(3);
                    passuser.name = sql_rd1.GetString(4);
                    passuser.email = sql_rd1.GetString(5);
                    passuser.enabled = sql_rd1.GetBoolean(6);
                    passuser.numWrongLogin = -1;
                    passuser.lastLoginInfo = null;
                    passuser.changePasswordAtFirstLogin = false;
                    passuser.requestNewPassword = false;
                    passuser.requestNewPasswordToken = null;
                }
                sql_rd1.Close();

                if (passusers_id != -1)
                {
                    passuser.numWrongLogin = LoadNumWrongLogin(sqlConnection, passusers_id);
                    passuser.lastLoginInfo = LoadLastLoginInfo(sqlConnection, passusers_id);
                    passuser.changePasswordAtFirstLogin = LoadChangePasswordAtFirstLogin(sqlConnection, passusers_id);
                    passuser.requestNewPassword = LoadRequestNewPassword(sqlConnection, passusers_id);
                    passuser.requestNewPasswordToken = LoadRequestNewPasswordToken(sqlConnection, passusers_id);
                }

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            if (passusers_id != -1)
                ret = passuser;

            return ret;
        }
        private Nullable<PassUser> LoadPassUser(int passuserId)
        {
            return LoadPassUser(passuserId);
        }

        /// <summary>
        /// Load number of wrong login
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="passusers_id"></param>
        /// <returns></returns>
        private static int LoadNumWrongLogin(SqlConnection sqlConnection, int passusers_id)
        {
            int ret = -1;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT passusersextra_value FROM ugp_passusersextra WHERE passusers_id = @passusers_id AND passusersextra_key = @passusersextra_key";
                sql_cm1.Parameters.Add("@passusers_id", SqlDbType.Int).Value = passusers_id;
                sql_cm1.Parameters.Add("@passusersextra_key", SqlDbType.Char, 4).Value = ABUserPassExtraKeys.NumWrongLoginKey;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = Convert.ToInt16(sql_rd1.GetString(0));
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        private int LoadNumWrongLogin(int passusers_id)
        {
            return LoadNumWrongLogin(passusers_id);
        }

        /// <summary>
        /// Load last login info
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="passusers_id"></param>
        /// <returns></returns>
        private static string LoadLastLoginInfo(SqlConnection sqlConnection, int passusers_id)
        {
            string ret = null;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT passusersextra_value FROM ugp_passusersextra WHERE passusers_id = @passusers_id AND passusersextra_key = @passusersextra_key";
                sql_cm1.Parameters.Add("@passusers_id", SqlDbType.Int).Value = passusers_id;
                sql_cm1.Parameters.Add("@passusersextra_key", SqlDbType.Char, 4).Value = ABUserPassExtraKeys.LastLoginInfoKey;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = sql_rd1.GetString(0);
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        private string LoadLastLoginInfo(int passusers_id)
        {
            return LoadLastLoginInfo(passusers_id);
        }

        /// <summary>
        /// Load change password at first login
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="passusers_id"></param>
        /// <returns></returns>
        private static bool LoadChangePasswordAtFirstLogin(SqlConnection sqlConnection, int passusers_id)
        {
            bool ret = false;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT passusersextra_value FROM ugp_passusersextra WHERE passusers_id = @passusers_id AND passusersextra_key = @passusersextra_key";
                sql_cm1.Parameters.Add("@passusers_id", SqlDbType.Int).Value = passusers_id;
                sql_cm1.Parameters.Add("@passusersextra_key", SqlDbType.Char, 4).Value = ABUserPassExtraKeys.ChangePasswordAtFirstLoginKey;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = (sql_rd1.GetString(0).CompareTo("1") == 0 ? true : false);
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        private bool LoadChangePasswordAtFirstLogin(int passusers_id)
        {
            return LoadChangePasswordAtFirstLogin(passusers_id);
        }

        /// <summary>
        /// Load request new password
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="passusers_id"></param>
        /// <returns></returns>
        private static bool LoadRequestNewPassword(SqlConnection sqlConnection, int passusers_id)
        {
            bool ret = false;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT passusersextra_value FROM ugp_passusersextra WHERE passusers_id = @passusers_id AND passusersextra_key = @passusersextra_key";
                sql_cm1.Parameters.Add("@passusers_id", SqlDbType.Int).Value = passusers_id;
                sql_cm1.Parameters.Add("@passusersextra_key", SqlDbType.Char, 4).Value = ABUserPassExtraKeys.RequestNewPasswordKey;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = (sql_rd1.GetString(0).CompareTo("1") == 0 ? true : false);
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        private bool LoadRequestNewPassword(int passusers_id)
        {
            return LoadRequestNewPassword(passusers_id);
        }

        /// <summary>
        /// Load request new password token
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="passusers_id"></param>
        /// <returns></returns>
        private static string LoadRequestNewPasswordToken(SqlConnection sqlConnection, int passusers_id)
        {
            string ret = "";

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT passusersextra_value FROM ugp_passusersextra WHERE passusers_id = @passusers_id AND passusersextra_key = @passusersextra_key";
                sql_cm1.Parameters.Add("@passusers_id", SqlDbType.Int).Value = passusers_id;
                sql_cm1.Parameters.Add("@passusersextra_key", SqlDbType.Char, 4).Value = ABUserPassExtraKeys.RequestNewPasswordTokenKey;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = sql_rd1.GetString(0);
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        private string LoadRequestNewPasswordToken(int passusers_id)
        {
            return LoadRequestNewPasswordToken(passusers_id);
        }

        /// <summary>
        /// Get current last login info
        /// </summary>
        /// <returns></returns>
        public static string GetCurrentLastLoginInfo()
        {
            string ret = "";
            IPHostEntry host;
            string localIP = "?";
            host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (IPAddress ip in host.AddressList)
            {
                if (ip.AddressFamily.ToString() == "InterNetwork")
                {
                    localIP = ip.ToString();
                }
            }
            ret += "IP: " + localIP;
            return ret;
        }

        /// <summary>
        /// Verify an hashed password
        /// </summary>
        /// <param name="password"></param>
        /// <param name="storedPassword"></param>
        /// <returns></returns>
        public static bool VerifyHashedPassword(string password, string storedPassword)
        {
            return ABUsersPassPassword.VerifyHashedPassword(password, storedPassword);
        }

        /// <summary>
        /// Hash a password
        /// </summary>
        /// <param name="password"></param>
        /// <returns></returns>
        public static string HashPassword(string password)
        {
            return ABUsersPassPassword.HashPassword(password);
        }

        /// <summary>
        /// Get a random Token
        /// </summary>
        /// <returns></returns>
        private static string GetRandomToken(int length)
        {
            string ret = "";

            string chars = "0123456789";
            char[] stringT = new char[length];
            Random random = new Random((int)System.DateTime.Now.Ticks);
            for (int i = 0; i < stringT.Length; i++)
            {
                stringT[i] = chars[random.Next(chars.Length)];
            }
            ret = new String(stringT);

            return ret;
        }

        /// <summary>
        /// Open Sql Connection
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <returns></returns>
        private static bool OpenSQLConnection(SqlConnection sqlConnection)
        {
            bool ret = false;

            try
            {
                if (sqlConnection != null)
                {
                    if (sqlConnection.State == ConnectionState.Closed || sqlConnection.State == ConnectionState.Broken)
                        sqlConnection.Open();

                    if (sqlConnection.State == ConnectionState.Open)
                    {
                        return true;
                    }
                }
            }
            catch { }

            return ret;
        }
    }
}
