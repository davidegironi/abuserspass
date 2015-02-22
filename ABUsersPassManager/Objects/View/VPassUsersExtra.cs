#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;

namespace AB.UsersPass.Manager.Objects.View
{
    class VPassUsersExtra
    {
        public int passusersextra_id { get; set; }

        public int passusers_id { get; set; }
        
        public string key { get; set; }
        public DateTime datetime { get; set; }
    }
}
