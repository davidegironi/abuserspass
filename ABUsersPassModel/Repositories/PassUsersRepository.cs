#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model;
using System;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;
#if NETFRAMEWORK
using AB.UsersPass.Model.Entity;
#else
using AB.UsersPass.Model.Entity.Models;
#endif
#if NETFRAMEWORK
using AB.UsersGroups.Model.Entity;
#else
using AB.UsersGroups.Model.Entity.Models;
#endif

namespace AB.UsersPass.Model
{
    public class PassUsersRepository : GenericDataRepository<ugp_passusers, ABUsersPassModel>
    {
        public PassUsersRepository() : base() { }

        /// <summary>
        /// Remove PassUsers and Users binded if possible
        /// </summary>
        /// <param name="items"></param>
        public void RemoveWithUser(params ugp_passusers[] items)
        {
            foreach (ugp_passusers item in items)
            {
                ugp_users user = BaseModel.usersgroupsmodel.Users.FirstOrDefault(r => r.users_id == item.users_id);
                if (BaseModel.usersgroupsmodel.Users.CanRemove(user))
                {
                    //remove me
                    Remove(items);

                    //remove user
                    BaseModel.usersgroupsmodel.Users.Remove(user);
                }
            }
        }


        /// <summary>
        /// Check if PassUsers and Users binded can be deleted
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool CanRemoveWithUser(out string[] errors, params ugp_passusers[] items)
        {
            bool ret = true;

            errors = new string[] { };

            foreach (ugp_passusers item in items)
            {
                ugp_users user = BaseModel.usersgroupsmodel.Users.FirstOrDefault(r => r.users_id == item.users_id);
                if (!BaseModel.usersgroupsmodel.Users.CanRemove(true, ref errors, user))
                {
                    ret = false;
                    break;
                }

                if (!base.CanRemove(false, ref errors, items))
                {
                    ret = false;
                    break;
                }
            }

            return ret;
        }
        public bool CanRemoveWithUser(params ugp_passusers[] items)
        {
            string[] errors = new string[] { };
            return CanRemoveWithUser(out errors, items);
        }


        /// <summary>
        /// Add PassUsers and Users entry
        /// </summary>
        /// <param name="items"></param>
        public override void Add(params ugp_passusers[] items)
        {
            //check if user exists or can be added
            foreach (ugp_passusers item in items)
            {
                int users_id = -1;
                if (BaseModel.usersgroupsmodel.Users.List(r => r.users_username == item.passusers_username).Count() > 0)
                {
                    users_id = BaseModel.usersgroupsmodel.Users.FirstOrDefault(r => r.users_username == item.passusers_username).users_id;
                }
                else
                {
                    ugp_users users = new ugp_users();
                    users.users_displayname = item.passusers_name;
                    users.users_username = item.passusers_username;
                    if (BaseModel.usersgroupsmodel.Users.CanAdd(users))
                    {
                        BaseModel.usersgroupsmodel.Users.Add(users);
                        users_id = users.users_id;
                    }
                }

                if (users_id != -1)
                {
                    item.users_id = users_id;
                }
            }

            base.Add(items);

            //add the password change request at first login
            foreach (ugp_passusers item in items)
            {
                BaseModel.PassUsersExtra.UpdateChangePasswordAtFirstLogin(item.passusers_id);
            }
        }


        /// <summary>
        /// Update PassUsers and Users entry
        /// </summary>
        /// <param name="items"></param>
        public override void Update(params ugp_passusers[] items)
        {
            //try to update existing user too
            foreach (ugp_passusers item in items)
            {
                ugp_users users = BaseModel.usersgroupsmodel.Users.FirstOrDefault(r => r.users_id == item.users_id);
                if (users != null && users.users_displayname != item.passusers_name)
                {
                    users.users_displayname = item.passusers_name;
                    try
                    {
                        BaseModel.usersgroupsmodel.Users.Update(users);
                    }
                    catch { }
                }

                if (item.passusers_passhash.CompareTo(BaseModel.PassUsers.Find(item.passusers_id).passusers_passhash) != 0)
                {
                    BaseModel.PassUsersExtra.UpdateChangePasswordAtFirstLogin(item.passusers_id);
                }
            }

            base.Update(items);
        }

        /// <summary>
        /// Remove PassUsers
        /// </summary>
        /// <param name="items"></param>
        public override void Remove(params ugp_passusers[] items)
        {
            //remove extra
            foreach (ugp_passusers item in items)
            {
                BaseModel.PassUsersExtra.Remove(BaseModel.PassUsersExtra.List(r => r.passusers_id == item.passusers_id).ToArray());
            }

            base.Remove(items);
        }

        /// <summary>
        /// Check if PassUsers can be added
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanAdd(ref string[] errors, params ugp_passusers[] items)
        {
            errors = new string[] { };

            bool ret = base.CanAdd(ref errors, items);
            if (!ret)
                return ret;

            foreach (ugp_passusers item in items)
            {
                try
                {
                    if (!Regex.Match(item.passusers_username, @"^[a-zA-Z0-9_\.'-]*$", RegexOptions.IgnoreCase).Success
                        ||
                        (item.passusers_username.Length < 1 || item.passusers_username.Length > 64)
                    )
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Username may contain letters (a-z, A-Z), numbers (0-9), dashes (-), underscores (_) and periods (.). It should be 1 to 64 lenght." }).ToArray();
                    }
                }
                catch
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Username could not be empty." }).ToArray();
                }

                if (!String.IsNullOrEmpty(item.passusers_email))
                {
                    try
                    {
                        MailAddress m = new MailAddress(item.passusers_email);
                    }
                    catch
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Invalid Email." }).ToArray();
                    }
                }
                else
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Email could not be empty." }).ToArray();
                }

                try
                {
                    if (item.passusers_name.Length < 1 || item.passusers_name.Length > 256)
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Name could not be empty." }).ToArray();
                    }
                }
                catch
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Name could not be empty." }).ToArray();
                }

                if (String.IsNullOrEmpty(item.passusers_passhash))
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Password hash could not be empty." }).ToArray();
                }

                if (ret)
                {
                    if (List(r => r.passusers_username == item.passusers_username).Count() > 0)
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "User already inserted." }).ToArray();
                    }
                }

                if (ret)
                {
                    if (BaseModel.usersgroupsmodel.Users.List(r => r.users_username == item.passusers_username).Count() <= 0)
                    {
                        //check if user can be added
                        ugp_users users = new ugp_users();
                        users.users_displayname = item.passusers_name;
                        users.users_username = item.passusers_username;
                        if (!BaseModel.usersgroupsmodel.Users.CanAdd(ref errors, users))
                        {
                            ret = false;
                        }
                    }
                }

                if (!ret)
                    break;
            }

            return ret;
        }


        /// <summary>
        /// Check if PassUsers can be updated
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanUpdate(ref string[] errors, params ugp_passusers[] items)
        {
            errors = new string[] { };

            bool ret = base.CanUpdate(ref errors, items);
            if (!ret)
                return ret;

            foreach (ugp_passusers item in items)
            {
                try
                {
                    if (!Regex.Match(item.passusers_username, @"^[a-zA-Z0-9_\.'-]*$", RegexOptions.IgnoreCase).Success
                        ||
                        (item.passusers_username.Length < 1 || item.passusers_username.Length > 64)
                    )
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Username may contain letters (a-z, A-Z), numbers (0-9), dashes (-), underscores (_) and periods (.). It should be 1 to 64 lenght." }).ToArray();
                    }
                }
                catch
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Username could not be empty." }).ToArray();
                }

                if (!String.IsNullOrEmpty(item.passusers_email))
                {
                    try
                    {
                        MailAddress m = new MailAddress(item.passusers_email);
                    }
                    catch
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Invalid Email." }).ToArray();
                    }
                }
                else
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Email could not be empty." }).ToArray();
                }

                try
                {
                    if (item.passusers_name.Length < 1 || item.passusers_name.Length > 256)
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Name could not be empty." }).ToArray();
                    }
                }
                catch
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Name could not be empty." }).ToArray();
                }

                if (String.IsNullOrEmpty(item.passusers_passhash))
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Password hash could not be empty." }).ToArray();
                }

                //can not change username
                if (ret)
                {
                    if (List(r => r.passusers_id == item.passusers_id && r.passusers_username != item.passusers_username).Count() > 0)
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "Can not change username." }).ToArray();
                    }
                }

                if (!ret)
                    break;
            }

            return ret;
        }

        /// <summary>
        /// Check if PassUsers can be removed
        /// </summary>
        /// <param name="checkForeingKeys"></param>
        /// <param name="excludedForeingKeys"></param>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public override bool CanRemove(bool checkForeingKeys, string[] excludedForeingKeys, ref string[] errors, params ugp_passusers[] items)
        {
            //do not check foreing keys, cause they will be deleted
            return base.CanRemove(false, null, ref errors, items);
        }

    }
}
