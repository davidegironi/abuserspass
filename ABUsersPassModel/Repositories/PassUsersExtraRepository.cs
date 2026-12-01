#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model;
using AB.UsersPass.Model.Helpers;
using System;
using System.Linq;
#if NETFRAMEWORK
using AB.UsersPass.Model.Entity;
#else
using AB.UsersPass.Model.Entity.Models;
#endif

namespace AB.UsersPass.Model
{
    public class PassUsersExtraRepository : GenericDataRepository<ugp_passusersextra, ABUsersPassModel>
    {
        public PassUsersExtraRepository() : base() { }

        /// <summary>
        /// Check if PassUsersExtra can be added
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanAdd(ref string[] errors, params ugp_passusersextra[] items)
        {
            errors = new string[] { };

            bool ret = base.CanAdd(ref errors, items);
            if (!ret)
                return ret;

            foreach (ugp_passusersextra item in items)
            {
                if (String.IsNullOrEmpty(item.passusersextra_key))
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Key could not be empty." }).ToArray();
                }

                if (ret)
                {
                    if (Any(r => r.passusersextra_key == item.passusersextra_key))
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Key already inserted." }).ToArray();
                    }
                }

                if (ret)
                {
                    if (!BaseModel.PassUsers.Any(r => r.passusers_id == item.passusers_id))
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "PassUser does not exists." }).ToArray();
                    }
                }

                if (!ret)
                    break;
            }

            return ret;
        }


        /// <summary>
        /// Update is disabled
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanUpdate(ref string[] errors, params ugp_passusersextra[] items)
        {
            errors = new string[] { };

            return false;
        }

        /// <summary>
        /// Purge extras
        /// </summary>
        public void Purge()
        {
            ugp_passusersextra[] passusersextraToRemove = new ugp_passusersextra[] { };
            foreach (ugp_passusersextra passusersextra in List())
            {
                if (passusersextra.passusersextra_key == ABUserPassExtraKeys.ChangePasswordAtFirstLoginKey && DateTime.Compare(passusersextra.passusersextra_datetime, DateTime.Now.AddDays(ABUserPassExtraKeys.ChangePasswordAtFirstLoginPurgeDays)) < 0)
                {
                    //disable user
                    ugp_passusers passusers = BaseModel.PassUsers.Find(passusersextra.passusers_id);
                    passusers.passusers_enabled = false;
                    passusers.passusers_notes = passusers.passusers_notes + Environment.NewLine + "User disabled. Password not changed at first login.";
                    BaseModel.PassUsers.Update(passusers);

                    if (passusersextraToRemove.Where(r => r.passusersextra_id == passusersextra.passusersextra_id).Count() <= 0)
                        passusersextraToRemove = passusersextraToRemove.Concat(new ugp_passusersextra[] { passusersextra }).ToArray();
                }
                else if (passusersextra.passusersextra_key == ABUserPassExtraKeys.RequestNewPasswordKey && DateTime.Compare(passusersextra.passusersextra_datetime, DateTime.Now.AddDays(ABUserPassExtraKeys.RequestNewPasswordPurgeDays)) < 0)
                {
                    if (passusersextraToRemove.Where(r => r.passusersextra_id == passusersextra.passusersextra_id).Count() <= 0)
                        passusersextraToRemove = passusersextraToRemove.Concat(new ugp_passusersextra[] { passusersextra }).ToArray();
                }
                else if (passusersextra.passusersextra_key == ABUserPassExtraKeys.RequestNewPasswordTokenKey && DateTime.Compare(passusersextra.passusersextra_datetime, DateTime.Now.AddDays(ABUserPassExtraKeys.RequestNewPasswordTokenPurgeDays)) < 0)
                {
                    if (passusersextraToRemove.Where(r => r.passusersextra_id == passusersextra.passusersextra_id).Count() <= 0)
                        passusersextraToRemove = passusersextraToRemove.Concat(new ugp_passusersextra[] { passusersextra }).ToArray();
                }
            }

            //remove passuserextra
            Remove(passusersextraToRemove);
        }

        /// <summary>
        /// Update a change password request at first login
        /// </summary>
        /// <param name="passusers_id"></param>
        public void UpdateChangePasswordAtFirstLogin(int passusers_id)
        {
            Remove(List(r => r.passusers_id == passusers_id && r.passusersextra_key == ABUserPassExtraKeys.ChangePasswordAtFirstLoginKey).ToArray());

            ugp_passusersextra passusersextra = new ugp_passusersextra();
            passusersextra.passusers_id = passusers_id;
            passusersextra.passusersextra_key = ABUserPassExtraKeys.ChangePasswordAtFirstLoginKey;
            passusersextra.passusersextra_value = "1";
            passusersextra.passusersextra_datetime = DateTime.Now;

            Add(passusersextra);
        }

        /// <summary>
        /// Update request new password
        /// </summary>
        /// <param name="passusers_id"></param>
        public void UpdateRequestNewPassword(int passusers_id)
        {
            Remove(List(r => r.passusers_id == passusers_id && r.passusersextra_key == ABUserPassExtraKeys.RequestNewPasswordKey).ToArray());
            Remove(List(r => r.passusers_id == passusers_id && r.passusersextra_key == ABUserPassExtraKeys.RequestNewPasswordTokenKey).ToArray());

            ugp_passusersextra passusersextra = new ugp_passusersextra();
            passusersextra.passusers_id = passusers_id;
            passusersextra.passusersextra_key = ABUserPassExtraKeys.RequestNewPasswordKey;
            passusersextra.passusersextra_value = "1";
            passusersextra.passusersextra_datetime = DateTime.Now;

            Add(passusersextra);
        }

        /// <summary>
        /// Update request new password token
        /// </summary>
        /// <param name="passusers_id"></param>
        public void UpdateRequestNewPasswordToken(int passusers_id)
        {
            Remove(List(r => r.passusers_id == passusers_id && r.passusersextra_key == ABUserPassExtraKeys.RequestNewPasswordKey).ToArray());
            Remove(List(r => r.passusers_id == passusers_id && r.passusersextra_key == ABUserPassExtraKeys.RequestNewPasswordTokenKey).ToArray());

            ugp_passusersextra passusersextra = new ugp_passusersextra();
            passusersextra.passusers_id = passusers_id;
            passusersextra.passusersextra_key = ABUserPassExtraKeys.RequestNewPasswordTokenKey;
            passusersextra.passusersextra_value = GetRandomToken(6);
            passusersextra.passusersextra_datetime = DateTime.Now;

            Add(passusersextra);
        }

        /// <summary>
        /// Update num of wrong login number
        /// </summary>
        /// <param name="passusers_id"></param>
        /// <param name="value"></param>
        public void UpdateNumWrongLogin(int passusers_id, string value)
        {
            try
            {
                int v = Int16.Parse(value);

                Remove(List(r => r.passusers_id == passusers_id && r.passusersextra_key == ABUserPassExtraKeys.NumWrongLoginKey).ToArray());

                ugp_passusersextra passusersextra = new ugp_passusersextra();
                passusersextra.passusers_id = passusers_id;
                passusersextra.passusersextra_key = ABUserPassExtraKeys.NumWrongLoginKey;
                passusersextra.passusersextra_value = v.ToString();
                passusersextra.passusersextra_datetime = DateTime.Now;

                Add(passusersextra);
            }
            catch { }
        }

        /// <summary>
        /// Update the add user confirm to wait status
        /// </summary>
        /// <param name="passusers_id"></param>
        public void UpdateAddUserConfirmToWait(int passusers_id)
        {
            foreach (ugp_passusersextra passusersextra in List(r => r.passusers_id == passusers_id && r.passusersextra_key == ABUserPassExtraKeys.AddUserConfirmKey))
            {
                passusersextra.passusersextra_key = ABUserPassExtraKeys.AddUserConfirmWaitKey;
                Update(passusersextra);
            }
        }

        /// <summary>
        /// Get a new random token
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        private string GetRandomToken(int length)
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

    }
}
