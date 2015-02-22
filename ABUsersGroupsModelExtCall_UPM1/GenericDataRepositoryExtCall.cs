#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AB.UsersPass.Model;

namespace AB.Data.Model.ExtCall
{
    public class GenericDataRepositoryExtCall : IGenericDataRepositoryExtCall
    {
        private ABUsersPassModel userspassmodel;

        public object CallerRepository { get; set; }

        public GenericDataRepositoryExtCall(object callerRepository)
        {
            this.CallerRepository = callerRepository;
            userspassmodel = new ABUsersPassModel(false);
        }

        public string DataModelNameAttached
        {
            get { return "ABUsersGroupsModel"; }
        }

        public GenericDataModel.ExtCallAttachPoint[] EnabledAttachPoints
        {
            get { return new GenericDataModel.ExtCallAttachPoint[] { GenericDataModel.ExtCallAttachPoint.AfterCanRemove }; }
        }

        public void AfterAdd(object[] items)
        {
            throw new System.NotImplementedException();
        }

        public bool AfterCanAdd(object[] items, ref string[] errors)
        {
            throw new System.NotImplementedException();
        }

        public bool AfterCanRemove(object[] items, ref string[] errors)
        {
            bool ret = true;

            if (CallerRepository.GetType().Name == "UsersRepository")
            {
                foreach (object item in items)
                {
                    int users_id = (int)item.GetType().GetProperty("users_id").GetValue(item, null);

                    if (userspassmodel.PassUsers.List(r => r.users_id == users_id).Count() > 0)
                    {
                        ret = false;
                        errors = errors.Concat(new string[] { "User as PassUsers dependencies." }).ToArray();
                    }
                }
            }

            return ret;
        }

        public bool AfterCanUpdate(object[] items, ref string[] errors)
        {
            throw new System.NotImplementedException();
        }

        public void AfterRemove(object[] items)
        {
            throw new System.NotImplementedException();
        }

        public void AfterUpdate(object[] items)
        {
            throw new System.NotImplementedException();
        }

        public void BeforeAdd(object[] items)
        {
            throw new System.NotImplementedException();
        }

        public void BeforeRemove(object[] items)
        {
            throw new System.NotImplementedException();
        }

        public void BeforeUpdate(object[] items)
        {
            throw new System.NotImplementedException();
        }

    }
}
