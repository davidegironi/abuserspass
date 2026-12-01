using System.Collections.Generic;

#nullable disable

namespace AB.UsersPass.Model.Entity.Models
{
    public partial class ugp_passusers
    {
        public ugp_passusers()
        {
            ugp_passusersextra = new HashSet<ugp_passusersextra>();
        }

        public int passusers_id { get; set; }
        public int users_id { get; set; }
        public string passusers_username { get; set; }
        public string passusers_name { get; set; }
        public string passusers_email { get; set; }
        public string passusers_passhash { get; set; }
        public bool passusers_enabled { get; set; }
        public string passusers_contacts { get; set; }
        public string passusers_notes { get; set; }

        public virtual ICollection<ugp_passusersextra> ugp_passusersextra { get; set; }
    }
}
