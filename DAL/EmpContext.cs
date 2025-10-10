using DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class EmpContext : DbContext
    {
        public DbSet<Agent> Agents { get; set; }

        public DbSet<Client> Clients { get; set; }

        public DbSet<Property> Properties { get; set; }

        public DbSet<Inquiry> Inquiries { get; set; }

        public DbSet<Favorite> Favorites { get; set; }
    }
}
