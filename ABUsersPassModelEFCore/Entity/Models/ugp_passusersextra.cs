using System;

#nullable disable

namespace AB.UsersPass.Model.Entity.Models
{
    public partial class ugp_passusersextra
    {
        public int passusersextra_id { get; set; }
        public int passusers_id { get; set; }
        public string passusersextra_key { get; set; }
        public string passusersextra_value { get; set; }
        public DateTime passusersextra_datetime { get; set; }

        public virtual ugp_passusers passusers { get; set; }
    }
}
