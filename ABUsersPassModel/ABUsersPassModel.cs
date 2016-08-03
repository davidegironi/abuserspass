#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model;
using AB.UsersGroups.Model;
using AB.UsersPass.Model.Entity;
using System;

namespace AB.UsersPass.Model
{
    public class ABUsersPassModel : GenericDataModel
    {
        // additional model
        internal ABUsersGroupsModel usersgroupsmodel;

        // Repositories
        public PassUsersRepository PassUsers { get; private set; }
        public PassUsersExtraRepository PassUsersExtra { get; private set; }

        /// <summary>
        /// Initialize UsersPassModel Model
        /// </summary>
        public ABUsersPassModel(bool loadExtCalls)
        {
            Type contextType = typeof(userspassEntities);
            object[] contextParameters = null;

            Initialize(loadExtCalls, contextType, contextParameters);

            //initialize additional model
            usersgroupsmodel = new ABUsersGroupsModel(false);
        }
    }
}
