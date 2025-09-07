using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace TestAuchTechAuthentication.Models
{
    public class UserDBContext : DbContext
    {
        public UserDBContext() : base("Default")
        {
            
        }
        public DbSet<User> Users { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
    }
}