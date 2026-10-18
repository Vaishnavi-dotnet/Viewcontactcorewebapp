using System;
using System.Collections.Generic;
using System.Text;

namespace ViewContact.DataAccess.Entities
{
    public class AdminUser
    {
        public int Id { get; set; }

        public string Username { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;
    }

}
