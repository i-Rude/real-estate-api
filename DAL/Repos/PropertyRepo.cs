using DAL.Interfaces;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class PropertyRepo : Repo, IRepo<Property, int, Property>
    {
        public Property Create(Property obj)
        {
            db.Properties.Add(obj);
            if (db.SaveChanges() > 0) return obj;
            return null;
        }

        public bool Delete(int id)
        {
            var ex = Read(id);
            db.Properties.Remove(ex);
            return db.SaveChanges() > 0;
        }

        public List<Property> Read()
        {
            return db.Properties.ToList();
        }

        public Property Read(int id)
        {
            return db.Properties.Find(id);
        }

        public Property Update(Property obj)
        {
            var ex = Read(obj.Id);
            db.Entry(ex).CurrentValues.SetValues(obj);
            if (db.SaveChanges() > 0) return obj;
            return null;
        }
    }
}
