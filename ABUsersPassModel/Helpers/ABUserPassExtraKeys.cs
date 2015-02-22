#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

namespace AB.UsersPass.Model.Helpers
{
    public class ABUserPassExtraKeys
    {
        public const string ChangePasswordAtFirstLoginKey = "PCAL";
        public const int ChangePasswordAtFirstLoginPurgeDays = -30;
        public const string RequestNewPasswordKey = "REPN";
        public const int RequestNewPasswordPurgeDays = -3;
        public const string RequestNewPasswordTokenKey = "REPT";
        public const int RequestNewPasswordTokenPurgeDays = -3;
        public const string NumWrongLoginKey = "WRGL";
        public const int NumWrongLoginPurgeDays = +1; //never expire
        public const string LastLoginInfoKey = "LLIK";
        public const int LastLoginInfoPurgeDays = +1; //never expire
    }
}
